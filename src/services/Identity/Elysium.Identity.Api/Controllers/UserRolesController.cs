using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Controllers;

[ApiController]
[Route("api/v1/users/{userId}/roles")]
[Authorize(Roles = IdentityRoles.SystemAdministrator)]
public sealed class UserRolesController : ControllerBase
{
    private readonly IUserRoleService _userRoleService;

    public UserRolesController(IUserRoleService userRoleService)
    {
        _userRoleService = userRoleService;
    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRole(
        string userId,
        [FromBody] ChangeUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        var correlationId =
            (Guid)HttpContext.Items[CorrelationIdMiddleware.ItemKey]!;

        var result = await _userRoleService.ChangeRoleAsync(
            userId,
            request.RoleName,
            request.Assign,
            request.Reason,
            correlationId,
            cancellationToken);

        return result switch
        {
            ChangeUserRoleResult.Updated => NoContent(),
            ChangeUserRoleResult.Unchanged => NoContent(),

            ChangeUserRoleResult.Unauthenticated =>
                Error(401, "Authentication is required.", correlationId),

            ChangeUserRoleResult.Forbidden =>
                Error(403, "You do not have permission.", correlationId),

            ChangeUserRoleResult.NotFound =>
                Error(404, "The account was not found.", correlationId),

            ChangeUserRoleResult.InvalidRole =>
                Error(400, "Choose an existing approved role.", correlationId),

            ChangeUserRoleResult.InvalidReason =>
                Error(400, "Provide a reason between 3 and 500 characters.",
                    correlationId),

            ChangeUserRoleResult.SelfAdministratorRemovalNotAllowed =>
                Error(409, "You cannot remove your own administrator role.",
                    correlationId),

            ChangeUserRoleResult.Conflict =>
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