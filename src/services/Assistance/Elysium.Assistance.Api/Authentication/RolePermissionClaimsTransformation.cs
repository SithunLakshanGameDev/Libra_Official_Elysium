using System.Security.Claims;
using Elysium.Assistance.Api.Authorization;
using Microsoft.AspNetCore.Authentication;

namespace Elysium.Assistance.Api.Authentication;

internal sealed class RolePermissionClaimsTransformation : IClaimsTransformation
{
    // Mirror Identity role names without a project reference (Docker build context is Assistance-only).
    private const string Citizen = "Citizen";
    private const string CaseManager = "CaseManager";
    private const string EmergencyCoordinator = "EmergencyCoordinator";
    private const string SystemAdministrator = "SystemAdministrator";

    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        if (principal.Identity is not ClaimsIdentity identity
            || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        if (identity.HasClaim(
                claim =>
                    claim.Type == AssistanceClaimTypes.Permission))
        {
            return Task.FromResult(principal);
        }

        var roles = principal.FindAll("role")
            .Select(claim => claim.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var permission in MapRolesToPermissions(roles))
        {
            identity.AddClaim(
                new Claim(
                    AssistanceClaimTypes.Permission,
                    permission));
        }

        return Task.FromResult(principal);
    }

    private static IEnumerable<string> MapRolesToPermissions(
        IReadOnlySet<string> roles)
    {
        if (roles.Contains(Citizen))
        {
            yield return AssistancePermissions.Submit;
            yield return AssistancePermissions.ReadOwn;
        }

        if (roles.Contains(EmergencyCoordinator)
            || roles.Contains(SystemAdministrator))
        {
            yield return AssistancePermissions.ManageIncidents;
            yield return AssistancePermissions.PublishAlerts;
        }

        if (roles.Contains(CaseManager)
            || roles.Contains(EmergencyCoordinator)
            || roles.Contains(SystemAdministrator))
        {
            yield return AssistancePermissions.Submit;
            yield return AssistancePermissions.ReadAll;
            yield return AssistancePermissions.Assign;
            yield return AssistancePermissions.ChangeStatus;
            yield return AssistancePermissions.Close;
            yield return AssistancePermissions.Escalate;
            yield return AssistancePermissions.ResolveEscalation;
            yield return AssistancePermissions.CaptureAiRecommendation;
            yield return AssistancePermissions.ReviewAiRecommendation;
            yield return AssistancePermissions.ReadAiReviews;
        }
    }
}
