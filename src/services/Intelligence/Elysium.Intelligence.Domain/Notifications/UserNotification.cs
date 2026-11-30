namespace Elysium.Intelligence.Domain.Notifications;

public sealed class UserNotification
{
    public Guid Id { get; private set; }

    public string? RecipientUserId { get; private set; }

    public string? RecipientRole { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public string? Link { get; private set; }

    public string SourceMessageId { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    private UserNotification()
    {
    }

    public static UserNotification Create(
        string? recipientUserId,
        string? recipientRole,
        string type,
        string title,
        string body,
        string? link,
        string sourceMessageId,
        DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            throw new ArgumentException("Notification type is required.", nameof(type));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Notification title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(sourceMessageId))
        {
            throw new ArgumentException("Source message ID is required.", nameof(sourceMessageId));
        }

        if (string.IsNullOrWhiteSpace(recipientUserId) && string.IsNullOrWhiteSpace(recipientRole))
        {
            throw new ArgumentException("A recipient user or role is required.");
        }

        return new UserNotification
        {
            Id = Guid.NewGuid(),
            RecipientUserId = string.IsNullOrWhiteSpace(recipientUserId) ? null : recipientUserId.Trim(),
            RecipientRole = string.IsNullOrWhiteSpace(recipientRole) ? null : recipientRole.Trim(),
            Type = type.Trim(),
            Title = title.Trim(),
            Body = body ?? string.Empty,
            Link = string.IsNullOrWhiteSpace(link) ? null : link.Trim(),
            SourceMessageId = sourceMessageId.Trim(),
            CreatedAtUtc = createdAtUtc.Kind == DateTimeKind.Utc
                ? createdAtUtc
                : DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc)
        };
    }
}