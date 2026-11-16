using Elysium.Identity.Application.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Elysium.Identity.Infrastructure.Identity;

public sealed class IdentitySeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly DemoAccountOptions _demoOptions;

    public IdentitySeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IOptions<DemoAccountOptions> demoOptions)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _demoOptions = demoOptions.Value;
    }

    public async Task SeedRolesAsync()
    {
        foreach (var roleName in IdentityRoles.All)
        {
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(
                new IdentityRole(roleName));

            EnsureSucceeded(result, $"create role '{roleName}'");
        }
    }

    public async Task SeedDemoAccountsAsync()
    {
        if (!_demoOptions.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_demoOptions.Password))
        {
            throw new InvalidOperationException(
                "Set DemoAccounts:Password in User Secrets before enabling demo accounts.");
        }

        foreach (var roleName in IdentityRoles.All)
        {
            var email = $"{roleName.ToLowerInvariant()}@example.test";
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = $"Demo {roleName}",
                    IsActive = true
                };

                var createResult = await _userManager.CreateAsync(
                    user,
                    _demoOptions.Password);

                EnsureSucceeded(
                    createResult,
                    $"create demo account for '{roleName}'");
            }

            if (!await _userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    roleName);

                EnsureSucceeded(
                    roleResult,
                    $"assign demo role '{roleName}'");
            }
        }
    }

    private static void EnsureSucceeded(
        IdentityResult result,
        string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(
            "; ",
            result.Errors.Select(error => error.Description));

        throw new InvalidOperationException(
            $"Could not {operation}: {errors}");
    }
}