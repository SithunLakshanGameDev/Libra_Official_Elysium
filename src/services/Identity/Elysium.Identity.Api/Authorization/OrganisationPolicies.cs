using Elysium.Identity.Application.Organisations;
using Microsoft.AspNetCore.Authorization;

namespace Elysium.Identity.Api.Authorization;

public static class OrganisationPolicies
{
    public const string Read = "Organisation.Read";
    public const string Manage = "Organisation.Manage";
}

public sealed record OrganisationRequirement(bool Manage) : IAuthorizationRequirement;

public sealed class OrganisationAuthorizationHandler(IOrganisationService organisations,
    IHttpContextAccessor accessor) : AuthorizationHandler<OrganisationRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
        OrganisationRequirement requirement)
    {
        var http = accessor.HttpContext;
        if (http is null || context.User.Identity?.IsAuthenticated != true) return;
        if (Guid.TryParse(http.Request.RouteValues["organisationId"]?.ToString(), out var id) &&
            await organisations.CanAccessAsync(id, requirement.Manage, http.RequestAborted))
            context.Succeed(requirement);
    }
}
