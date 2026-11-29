using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Authentication;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Contracts.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Controllers;

[ApiController]
[Route("api/v1/users/invitations")]
[Authorize(Roles = IdentityRoles.SystemAdministrator)]
public sealed class InvitationsController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public InvitationsController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateInvitationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateInvitationRequest request,
        CancellationToken cancellationToken)
    {
        var actorId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(actorId))
        {
            return Challenge();
        }

        var result = await _authenticationService.CreateStaffInvitationAsync(
            request.Email,
            request.FullName,
            request.RoleName,
            actorId,
            request.Reason,
            cancellationToken);

        if (result.Status != 201 || result.InvitationToken is null)
        {
            var problem = new ProblemDetails
            {
                Status = result.Status,
                Title = "Invitation could not be created.",
                Detail = result.Error,
                Instance = Request.Path.Value
            };
            problem.Extensions["correlationId"] =
                HttpContext.Items[CorrelationIdMiddleware.ItemKey]?.ToString();
            return new ObjectResult(problem)
            {
                StatusCode = result.Status,
                ContentTypes = { "application/problem+json" }
            };
        }

        return StatusCode(StatusCodes.Status201Created, new CreateInvitationResponse
        {
            InvitationToken = result.InvitationToken,
            Email = result.Email!,
            RoleName = result.RoleName!,
            ExpiresAtUtc = result.ExpiresAtUtc!.Value
        });
    }
}
