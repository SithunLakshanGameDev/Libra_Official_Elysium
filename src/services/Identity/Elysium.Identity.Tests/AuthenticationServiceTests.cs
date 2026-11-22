using Elysium.Identity.Infrastructure.Authentication;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Elysium.Identity.Tests;

public class AuthenticationServiceTests
{
    [Theory]
    [InlineData("unknown")]
    [InlineData("inactive")]
    [InlineData("locked")]
    [InlineData("incorrect-password")]
    public async Task Login_WhenRejected_ReturnsNoTokens(string scenario)
    {
        // No database provider: rejected logins must not save tokens.
        await using var db = new IdentityDbContext(
            new DbContextOptionsBuilder<IdentityDbContext>().Options);

        var users = Substitute.For<UserManager<ApplicationUser>>(
            Substitute.For<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

        const string email = "citizen@example.test";
        const string suppliedPassword = "Dummy-Test-Password!42";

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "Test Citizen",
            IsActive = scenario != "inactive",
            LockoutEnabled = true
        };

        users.FindByEmailAsync(email)
            .Returns(Task.FromResult<ApplicationUser?>(
                scenario == "unknown" ? null : user));

        users.IsLockedOutAsync(user)
            .Returns(Task.FromResult(scenario == "locked"));

        users.CheckPasswordAsync(user, suppliedPassword)
            .Returns(Task.FromResult(false));

        users.GetLockoutEnabledAsync(user)
            .Returns(Task.FromResult(true));

        users.AccessFailedAsync(user)
            .Returns(Task.FromResult(IdentityResult.Success));

        var options = Options.Create(new JwtOptions
        {
            Issuer = "Elysium.Tests",
            Audience = "Elysium.Tests",
            SigningKey = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(
                    "TestOnlySigningKey-NotForProduction-123456789!")),
            AccessTokenMinutes = 15
        });

        var service = new IdentityAuthenticationService(
            users,
            db,
            options);

        var result = await service.LoginAsync(email, suppliedPassword);

        Assert.Null(result);

        await users.Received(1).FindByEmailAsync(email);

        // Rejected logins must not proceed to token role claims.
        await users.DidNotReceive()
            .GetRolesAsync(Arg.Any<ApplicationUser>());

        if (scenario == "incorrect-password")
        {
            await users.Received(1)
                .CheckPasswordAsync(user, suppliedPassword);

            await users.Received(1).AccessFailedAsync(user);
        }
        else
        {
            await users.DidNotReceive()
                .CheckPasswordAsync(
                    Arg.Any<ApplicationUser>(),
                    Arg.Any<string>());

            await users.DidNotReceive()
                .AccessFailedAsync(Arg.Any<ApplicationUser>());
        }
    }
}