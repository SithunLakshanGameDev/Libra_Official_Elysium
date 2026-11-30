namespace Elysium.Intelligence.Domain.Notifications;

public sealed class NotificationRead
{
    public string UserId { get; private set; } = string.Empty;

    public Guid NotificationId { get; private set; }

    public DateTime ReadAtUtc { get; private set; }

    private NotificationRead()
    {
    }

    public static NotificationRead Create(string userId, Guid notificationId, DateTime readAtUtc)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        if (notificationId == Guid.Empty)
        {
            throw new ArgumentException("Notification ID is required.", nameof(notificationId));
        }

        return new NotificationRead
        {
            UserId = userId.Trim(),
            NotificationId = notificationId,
            ReadAtUtc = readAtUtc.Kind == DateTimeKind.Utc
                ? readAtUtc
                : DateTime.SpecifyKind(readAtUtc, DateTimeKind.Utc)
        };
    }
}