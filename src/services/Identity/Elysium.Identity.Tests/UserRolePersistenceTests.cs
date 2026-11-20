using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Elysium.Identity.Tests;

public class UserRolePersistenceTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ChangeRole_WhenAdministrator_SavesRoleChangeAndEvent(
        bool assign)
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<IdentityDbContext>(
            options => options.UseSqlite(connection));

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<IdentityDbContext>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<IdentityDbContext>();

        await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        Assert.True((await roles.CreateAsync(
            new IdentityRole(IdentityRoles.SystemAdministrator))).Succeeded);

        var targetRole = new IdentityRole(IdentityRoles.VolunteerCoordinator);
        Assert.True((await roles.CreateAsync(targetRole)).Succeeded);

        var administrator = new ApplicationUser
        {
            UserName = "admin@example.test",
            Email = "admin@example.test",
            FullName = "Test Administrator",
            IsActive = true
        };

        var target = new ApplicationUser
        {
            UserName = "volunteer@example.test",
            Email = "volunteer@example.test",
            FullName = "Test Volunteer",
            IsActive = true
        };

        Assert.True((await users.CreateAsync(administrator)).Succeeded);
        Assert.True((await users.CreateAsync(target)).Succeeded);

        Assert.True((await users.AddToRoleAsync(
            administrator,
            IdentityRoles.SystemAdministrator)).Succeeded);

        // For the removal case, give the user the role first.
        if (!assign)
        {
            Assert.True((await users.AddToRoleAsync(
                target,
                IdentityRoles.VolunteerCoordinator)).Succeeded);
        }

        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.IsAuthenticated.Returns(true);
        currentUser.UserId.Returns(administrator.Id);
        currentUser.IsInRole(IdentityRoles.SystemAdministrator).Returns(true);

        var service = new UserRoleService(db, users, currentUser);
        var correlationId = Guid.NewGuid();
        var originalSecurityStamp = target.SecurityStamp;

        var result = await service.ChangeRoleAsync(
            target.Id,
            IdentityRoles.VolunteerCoordinator,
            assign,
            "  Responsibilities changed  ",
            correlationId);

        Assert.Equal(ChangeUserRoleResult.Updated, result);

        // Verify the stored values through a separate database context.
        await using var verificationScope = provider.CreateAsyncScope();

        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<IdentityDbContext>();

        var hasRole = await verificationDb.UserRoles.AnyAsync(
            membership => membership.UserId == target.Id &&
                          membership.RoleId == targetRole.Id);

        Assert.Equal(assign, hasRole);

        var savedUser = await verificationDb.Users.SingleAsync(
            user => user.Id == target.Id);

        Assert.NotEqual(originalSecurityStamp, savedUser.SecurityStamp);

        var message = await verificationDb.OutboxMessages.SingleAsync();

        Assert.Equal(nameof(UserRoleChanged), message.EventType);
        Assert.Equal(correlationId, message.CorrelationId);
        Assert.Null(message.PublishedAtUtc);

        var payload = JsonSerializer.Deserialize<UserRoleChanged>(
            message.Payload,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.NotNull(payload);
        Assert.Equal(target.Id, payload.UserId);
        Assert.Equal(administrator.Id, payload.ChangedByUserId);
        Assert.Equal(IdentityRoles.VolunteerCoordinator, payload.RoleName);
        Assert.Equal(assign, payload.Assigned);
        Assert.Equal("Responsibilities changed", payload.Reason);
    }
}