using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize(Roles = IdentityRoles.SystemAdministrator)]
public sealed class UsersController : ControllerBase
{
    private readonly IAccountStatusService _accountStatusService;

    public UsersController(IAccountStatusService accountStatusService)
    {
        _accountStatusService = accountStatusService;
    }

    [HttpPatch("{userId}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeStatus(
        string userId,
        [FromBody] ChangeAccountStatusRequest request,
        CancellationToken cancellationToken)
    {
        var correlationId =
            (Guid)HttpContext.Items[CorrelationIdMiddleware.ItemKey]!;

        var result = await _accountStatusService.ChangeStatusAsync(
            userId,
            request.IsActive,
            request.Reason,
            correlationId,
            cancellationToken);

        return result switch
        {
            ChangeAccountStatusResult.Updated => NoContent(),
            ChangeAccountStatusResult.Unchanged => NoContent(),

            ChangeAccountStatusResult.Unauthenticated =>
                Error(401, "Authentication is required.", correlationId),

            ChangeAccountStatusResult.Forbidden =>
                Error(403, "You do not have permission.", correlationId),

            ChangeAccountStatusResult.NotFound =>
                Error(404, "The account was not found.", correlationId),

            ChangeAccountStatusResult.InvalidReason =>
                Error(400, "Provide a reason between 3 and 500 characters.",
                    correlationId),

            ChangeAccountStatusResult.SelfDeactivationNotAllowed =>
                Error(409, "You cannot deactivate your own account.",
                    correlationId),

            ChangeAccountStatusResult.Conflict =>
                Error(409, "The account changed. Reload it and try again.",
                    correlationId),

            _ => Error(500, "The operation could not be completed.",
                correlationId)
        };
    }

    private ObjectResult Error(
        int status,
        string title,
        Guid correlationId)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Instance = HttpContext.Request.Path.Value
        };

        problem.Extensions["correlationId"] = correlationId.ToString();

        var response = new ObjectResult(problem)
        {
            StatusCode = status
        };

        response.ContentTypes.Add("application/problem+json");
        return response;
    }
}