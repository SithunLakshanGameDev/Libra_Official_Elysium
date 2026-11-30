using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Domain.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class UserNotificationService : IUserNotificationService
{
    private readonly IntelligenceDbContext _db;

    public UserNotificationService(IntelligenceDbContext db)
    {
        _db = db;
    }

    public async Task<UserNotificationDto> CreateAsync(
        CreateUserNotificationCommand command,
        CancellationToken cancellationToken)
    {
        var existing = await _db.UserNotifications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.SourceMessageId == command.SourceMessageId,
                cancellationToken);
        if (existing is not null)
        {
            return ToDto(existing, isRead: false);
        }

        var entity = UserNotification.Create(
            command.RecipientUserId,
            command.RecipientRole,
            command.Type,
            command.Title,
            command.Body,
            command.Link,
            command.SourceMessageId,
            DateTime.UtcNow);

        _db.UserNotifications.Add(entity);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            var raced = await _db.UserNotifications
                .AsNoTracking()
                .FirstAsync(x => x.SourceMessageId == command.SourceMessageId, cancellationToken);
            return ToDto(raced, isRead: false);
        }

        return ToDto(entity, isRead: false);
    }

    public async Task<IReadOnlyList<UserNotificationDto>> ListForUserAsync(
        string userId,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        var roleSet = new HashSet<string>(roles.Where(r => !string.IsNullOrWhiteSpace(r)), StringComparer.OrdinalIgnoreCase);

        var query = _db.UserNotifications.AsNoTracking()
            .Where(n =>
                n.RecipientUserId == userId
                || (n.RecipientRole != null && roleSet.Contains(n.RecipientRole)));

        var notifications = await query
            .OrderByDescending(n => n.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        if (notifications.Count == 0)
        {
            return [];
        }

        var ids = notifications.Select(n => n.Id).ToList();
        var readIds = await _db.NotificationReads
            .AsNoTracking()
            .Where(r => r.UserId == userId && ids.Contains(r.NotificationId))
            .Select(r => r.NotificationId)
            .ToHashSetAsync(cancellationToken);

        return notifications
            .Select(n => ToDto(n, readIds.Contains(n.Id)))
            .ToList();
    }

    public async Task MarkReadAsync(string userId, Guid notificationId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        if (notificationId == Guid.Empty)
        {
            throw new ArgumentException("Notification ID is required.", nameof(notificationId));
        }

        var exists = await _db.NotificationReads
            .AnyAsync(r => r.UserId == userId && r.NotificationId == notificationId, cancellationToken);
        if (exists)
        {
            return;
        }

        _db.NotificationReads.Add(NotificationRead.Create(userId, notificationId, DateTime.UtcNow));
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllReadAsync(
        string userId,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        var roleSet = new HashSet<string>(roles.Where(r => !string.IsNullOrWhiteSpace(r)), StringComparer.OrdinalIgnoreCase);

        var unreadIds = await _db.UserNotifications
            .AsNoTracking()
            .Where(n =>
                n.RecipientUserId == userId
                || (n.RecipientRole != null && roleSet.Contains(n.RecipientRole)))
            .Select(n => n.Id)
            .ToListAsync(cancellationToken);

        if (unreadIds.Count == 0)
        {
            return;
        }

        var alreadyRead = await _db.NotificationReads
            .AsNoTracking()
            .Where(r => r.UserId == userId && unreadIds.Contains(r.NotificationId))
            .Select(r => r.NotificationId)
            .ToHashSetAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var id in unreadIds)
        {
            if (alreadyRead.Contains(id))
            {
                continue;
            }

            _db.NotificationReads.Add(NotificationRead.Create(userId, id, now));
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static UserNotificationDto ToDto(UserNotification entity, bool isRead)
    {
        return new UserNotificationDto(
            entity.Id,
            entity.Type,
            entity.Title,
            entity.Body,
            entity.Link,
            entity.CreatedAtUtc,
            isRead);
    }
}