using Elysium.Identity.Application.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Elysium.Identity.Api.Features.Settings;

public static class SettingsPolicies
{
    /// <summary>Any signed-in account that holds at least one approved Elysium role may manage its own settings.</summary>
    public const string Self = "Settings.Self";

    public static void AddSelfPolicy(AuthorizationOptions options) =>
        options.AddPolicy(Self, policy => policy
            .RequireAuthenticatedUser()
            .RequireAssertion(context => context.User.FindAll("role")
                .Any(claim => IdentityRoles.All.Contains(claim.Value))));
}
