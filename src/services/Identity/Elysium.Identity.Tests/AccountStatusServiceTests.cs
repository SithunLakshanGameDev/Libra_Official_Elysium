using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Elysium.Identity.Tests;

public class AccountStatusServiceTests
{
    [Fact]
    public async Task ChangeStatus_WhenNotLoggedIn_ReturnsUnauthenticated()
    {
        // No database provider: this request must be rejected
        // before the service attempts database access.
        await using var db = new IdentityDbContext(
            new DbContextOptionsBuilder<IdentityDbContext>().Options);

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

        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.IsAuthenticated.Returns(false);

        var service = new AccountStatusService(
            db,
            userManager,
            currentUser);

        var result = await service.ChangeStatusAsync(
            Guid.NewGuid().ToString(),
            false,
            "Account suspended for review",
            Guid.NewGuid());

        Assert.Equal(
            ChangeAccountStatusResult.Unauthenticated,
            result);

        await userManager.DidNotReceive()
            .FindByIdAsync(Arg.Any<string>());
    }

    [Fact]
    public async Task ChangeStatus_WhenNotAdministrator_ReturnsForbidden()
    {
        // No database provider: this request must be rejected
        // before the service attempts database access.
        await using var db = new IdentityDbContext(
            new DbContextOptionsBuilder<IdentityDbContext>().Options);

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

        var currentUser = Substitute.For<ICurrentUser>();
            currentUser.IsAuthenticated.Returns(true);
            currentUser.UserId.Returns(Guid.NewGuid().ToString());
            currentUser.IsInRole(IdentityRoles.SystemAdministrator).Returns(false);

        var service = new AccountStatusService(
            db,
            userManager,
            currentUser);

        var result = await service.ChangeStatusAsync(
            Guid.NewGuid().ToString(),
            false,
            "Account suspended for review",
            Guid.NewGuid());

        Assert.Equal(
            ChangeAccountStatusResult.Forbidden,
            result);

        await userManager.DidNotReceive()
            .FindByIdAsync(Arg.Any<string>());
    }
}