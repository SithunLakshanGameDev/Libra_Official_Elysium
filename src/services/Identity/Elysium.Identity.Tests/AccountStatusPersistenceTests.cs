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

public class AccountStatusPersistenceTests
{
    [Fact]
    public async Task ChangeStatus_WhenAdministrator_DeactivatesUserAndStoresEvent()
    {
        // This database exists only while the connection is open.
        await using var connection = new SqliteConnection("Data Source=:memory:");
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

        var administrator = new ApplicationUser
        {
            UserName = "admin@example.test",
            Email = "admin@example.test",
            FullName = "Test Administrator",
            IsActive = true
        };

        var target = new ApplicationUser
        {
            UserName = "citizen@example.test",
            Email = "citizen@example.test",
            FullName = "Test Citizen",
            IsActive = true
        };

        Assert.True((await users.CreateAsync(administrator)).Succeeded);
        Assert.True((await users.CreateAsync(target)).Succeeded);

        Assert.True((await users.AddToRoleAsync(
            administrator,
            IdentityRoles.SystemAdministrator)).Succeeded);

        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.IsAuthenticated.Returns(true);
        currentUser.UserId.Returns(administrator.Id);
        currentUser.IsInRole(IdentityRoles.SystemAdministrator).Returns(true);

        var service = new AccountStatusService(db, users, currentUser);
        var correlationId = Guid.NewGuid();
        var previousSecurityStamp = target.SecurityStamp;

        var result = await service.ChangeStatusAsync(
            target.Id,
            false,
            "  Account suspended for review  ",
            correlationId);

        Assert.Equal(ChangeAccountStatusResult.Updated, result);

        // Read using a separate context to verify persisted data.
        await using var verificationScope = provider.CreateAsyncScope();
        var verificationDb = verificationScope.ServiceProvider
            .GetRequiredService<IdentityDbContext>();

        var savedUser = await verificationDb.Users
            .SingleAsync(user => user.Id == target.Id);

        Assert.False(savedUser.IsActive);
        Assert.NotEqual(previousSecurityStamp, savedUser.SecurityStamp);

        var message = await verificationDb.OutboxMessages.SingleAsync();

        Assert.Equal(nameof(UserAccountStatusChanged), message.EventType);
        Assert.Equal(1, message.EventVersion);
        Assert.Equal(correlationId, message.CorrelationId);
        Assert.Equal("IdentityService", message.Producer);
        Assert.NotEqual(Guid.Empty, message.MessageId);
        Assert.Null(message.PublishedAtUtc);

        var payload = JsonSerializer.Deserialize<UserAccountStatusChanged>(
            message.Payload,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.NotNull(payload);
        Assert.Equal(target.Id, payload.UserId);
        Assert.Equal(administrator.Id, payload.ChangedByUserId);
        Assert.True(payload.PreviousIsActive);
        Assert.False(payload.NewIsActive);
        Assert.Equal("Account suspended for review", payload.Reason);
    }
}