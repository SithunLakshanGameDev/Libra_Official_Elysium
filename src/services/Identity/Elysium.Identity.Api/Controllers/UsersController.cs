using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Contracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public sealed class UsersController : ControllerBase
{
    private readonly IAccountStatusService _accountStatusService;
    private readonly IUserDirectoryService _userDirectoryService;

    public UsersController(
        IAccountStatusService accountStatusService,
        IUserDirectoryService userDirectoryService)
    {
        _accountStatusService = accountStatusService;
        _userDirectoryService = userDirectoryService;
    }

    [HttpGet]
    [Authorize(Roles = $"{IdentityRoles.SystemAdministrator},{IdentityRoles.EmergencyCoordinator}")]
    [ProducesResponseType(typeof(UsersPageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(
        [FromQuery] string? role,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var correlationId =
            (Guid)HttpContext.Items[CorrelationIdMiddleware.ItemKey]!;

        var (result, pageResult) = await _userDirectoryService.ListByRoleAsync(
            role,
            page,
            pageSize,
            cancellationToken);

        return result switch
        {
            ListUsersByRoleResult.Success => Ok(new UsersPageResponse
            {
                PageNumber = pageResult!.PageNumber,
                PageSize = pageResult.PageSize,
                Total = pageResult.Total,
                Items = pageResult.Items
                    .Select(item => new UserListItemResponse
                    {
                        UserId = item.UserId,
                        FullName = item.FullName,
                        Email = item.Email
                    })
                    .ToList()
            }),

            ListUsersByRoleResult.Unauthenticated =>
                Error(401, "Authentication is required.", correlationId),

            ListUsersByRoleResult.Forbidden =>
                Error(403, "You do not have permission.", correlationId),

            ListUsersByRoleResult.InvalidRole =>
                Error(400, "A valid role query parameter is required.", correlationId),

            ListUsersByRoleResult.InvalidPaging =>
                Error(400, "Page must be at least 1 and pageSize must be between 1 and 100.", correlationId),

            _ => Error(500, "The operation could not be completed.", correlationId)
        };
    }

    [HttpPatch("{userId}/status")]
    [Authorize(Roles = IdentityRoles.SystemAdministrator)]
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