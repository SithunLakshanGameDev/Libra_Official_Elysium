using System.Security.Claims;
using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Application.AssistanceRequests.Models;

namespace Elysium.Assistance.Api.Identity;

internal static class CurrentUserIdentity
{
    public static bool TryGetUserId(
        ClaimsPrincipal user,
        out Guid userId)
    {
        ArgumentNullException.ThrowIfNull(user);

        var claimValue =
            user.FindFirstValue("sub")
            ?? user.FindFirstValue(
                ClaimTypes.NameIdentifier);

        return Guid.TryParse(claimValue, out userId)
            && userId != Guid.Empty;
    }

    public static AssistanceRequestAccessContext
        CreateAccessContext(ClaimsPrincipal user)
    {
        if (!TryGetUserId(user, out var userId))
        {
            throw new InvalidOperationException(
                "A valid subject claim is required.");
        }

        var permissions = user
            .FindAll(AssistanceClaimTypes.Permission)
            .Select(claim => claim.Value)
            .ToHashSet(StringComparer.Ordinal);

        var canReadAll = permissions.Contains(
            AssistancePermissions.ReadAll);

        var canReadScoped = permissions.Contains(
            AssistancePermissions.ReadScoped);

        var crisisIds = canReadScoped
            ? ParseGuidClaims(
                user,
                AssistanceClaimTypes.CrisisScope)
            : new HashSet<Guid>();

        var operationalAreaIds = canReadScoped
            ? ParseGuidClaims(
                user,
                AssistanceClaimTypes
                    .OperationalAreaScope)
            : new HashSet<Guid>();

        return new AssistanceRequestAccessContext(
            userId,
            canReadAll,
            crisisIds,
            operationalAreaIds);
    }

    private static IReadOnlySet<Guid> ParseGuidClaims(
        ClaimsPrincipal user,
        string claimType)
    {
        return user.FindAll(claimType)
            .Select(claim => claim.Value)
            .Select(value =>
                Guid.TryParse(value, out var id)
                    ? id
                    : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .ToHashSet();
    }
}