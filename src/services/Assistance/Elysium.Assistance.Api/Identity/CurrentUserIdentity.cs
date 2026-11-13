using System.Security.Claims;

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

        return Guid.TryParse(claimValue, out userId);
    }
}