namespace Elysium.Intelligence.Application.Notifications;

public interface IUserNotificationService
{
    Task<UserNotificationDto> CreateAsync(
        CreateUserNotificationCommand command,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<UserNotificationDto>> ListForUserAsync(
        string userId,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken);

    Task MarkReadAsync(string userId, Guid notificationId, CancellationToken cancellationToken);

    Task MarkAllReadAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken);
}

public sealed record CreateUserNotificationCommand(
    string? RecipientUserId,
    string? RecipientRole,
    string Type,
    string Title,
    string Body,
    string? Link,
    string SourceMessageId);

public sealed record UserNotificationDto(
    Guid Id,
    string Type,
    string Title,
    string Body,
    string? Link,
    DateTime CreatedAtUtc,
    bool IsRead);