using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Tests.Notifications;

public sealed class UserNotificationServiceTests
{
    [Fact]
    public async Task CreateAsync_WithSameSourceMessageId_IsIdempotent()
    {
        await using var db = CreateDb();
        var service = new UserNotificationService(db);
        var command = new CreateUserNotificationCommand(
            Guid.NewGuid().ToString("D"),
            null,
            "test",
            "Title",
            "Body",
            null,
            "source-abc");

        var first = await service.CreateAsync(command, CancellationToken.None);
        var second = await service.CreateAsync(command with { Title = "Different" }, CancellationToken.None);

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(1, await db.UserNotifications.CountAsync());
    }

    [Fact]
    public async Task ListForUserAsync_ReflectsMarkRead()
    {
        await using var db = CreateDb();
        var service = new UserNotificationService(db);
        var userId = Guid.NewGuid().ToString("D");
        var created = await service.CreateAsync(
            new CreateUserNotificationCommand(
                userId,
                null,
                "test",
                "Hello",
                "World",
                null,
                "read-test"),
            CancellationToken.None);

        var before = await service.ListForUserAsync(userId, [], CancellationToken.None);
        Assert.Single(before);
        Assert.False(before[0].IsRead);

        await service.MarkReadAsync(userId, created.Id, CancellationToken.None);

        var after = await service.ListForUserAsync(userId, [], CancellationToken.None);
        Assert.Single(after);
        Assert.True(after[0].IsRead);
    }

    private static IntelligenceDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<IntelligenceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new IntelligenceDbContext(options);
    }
}