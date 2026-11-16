using Elysium.Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Elysium.Identity.Application.Authorization;

namespace Elysium.Identity.Tests;

public class IdentitySeederTests
{
    [Fact]
    public async Task SeedDemoAccounts_WhenDisabled_DoesNotCreateAccounts()
    {
        // Arrange: use simulated managers, without a database.
        var roleManager = Substitute.For<RoleManager<IdentityRole>>(
            Substitute.For<IRoleStore<IdentityRole>>(),
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        var userManager = Substitute.For<UserManager<ApplicationUser>>(
            Substitute.For<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

        var options = Options.Create(new DemoAccountOptions
        {
            Enabled = false
        });

        var seeder = new IdentitySeeder(
            roleManager,
            userManager,
            options);

        // Act: attempt to seed while disabled.
        await seeder.SeedDemoAccountsAsync();

        // Assert: no account lookup, creation or role assignment occurred.
        await userManager.DidNotReceive()
            .FindByEmailAsync(Arg.Any<string>());

        await userManager.DidNotReceive()
            .CreateAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());

        await userManager.DidNotReceive()
            .AddToRoleAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());
    }

    [Fact]
    public async Task SeedDemoAccounts_WhenPasswordMissing_ThrowsBeforeCreatingAccounts()
    {
        // Arrange: use simulated managers, without a database.
        var roleManager = Substitute.For<RoleManager<IdentityRole>>(
            Substitute.For<IRoleStore<IdentityRole>>(),
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        var userManager = Substitute.For<UserManager<ApplicationUser>>(
            Substitute.For<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

        var options = Options.Create(new DemoAccountOptions
        {
            Enabled = true,
            Password = string.Empty
        });


        var seeder = new IdentitySeeder(
            roleManager,
            userManager,
            options);

        // Act: attempt to seed while disabled.
        await Assert.ThrowsAsync<InvalidOperationException>(
    () => seeder.SeedDemoAccountsAsync());

        // Assert: no account lookup, creation or role assignment occurred.
        await userManager.DidNotReceive()
            .FindByEmailAsync(Arg.Any<string>());

        await userManager.DidNotReceive()
            .CreateAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());

        await userManager.DidNotReceive()
            .AddToRoleAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());
    }

        [Fact]
    public async Task SeedDemoAccounts_WhenAccountsAndRolesExist_DoesNotDuplicateThem()
    {
        var roleManager = Substitute.For<RoleManager<IdentityRole>>(
            Substitute.For<IRoleStore<IdentityRole>>(),
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        var userManager = Substitute.For<UserManager<ApplicationUser>>(
            Substitute.For<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

        // Pretend every demo account already has its intended role.
        var existingUsers = new Dictionary<string, ApplicationUser>();

        foreach (var roleName in IdentityRoles.All)
        {
            var email = $"{roleName.ToLowerInvariant()}@example.test";
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = $"Demo {roleName}"
            };

            existingUsers.Add(roleName, user);

            userManager.FindByEmailAsync(email)
                .Returns(Task.FromResult<ApplicationUser?>(user));

            userManager.IsInRoleAsync(user, roleName)
                .Returns(Task.FromResult(true));
        }

        var options = Options.Create(new DemoAccountOptions
        {
            Enabled = true,
            Password = "TestOnly-NotARealPassword!42"
        });

        var seeder = new IdentitySeeder(
            roleManager,
            userManager,
            options);

        await seeder.SeedDemoAccountsAsync();

        // Confirm that the seeder actually checked every account.
        foreach (var roleName in IdentityRoles.All)
        {
            var user = existingUsers[roleName];

            await userManager.Received(1)
                .FindByEmailAsync(user.Email!);

            await userManager.Received(1)
                .IsInRoleAsync(user, roleName);
        }

        await userManager.DidNotReceive()
            .CreateAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());

        await userManager.DidNotReceive()
            .AddToRoleAsync(
                Arg.Any<ApplicationUser>(),
                Arg.Any<string>());
    }

}
