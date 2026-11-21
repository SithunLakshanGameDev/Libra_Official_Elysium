using Elysium.Intelligence.Domain.Notifications;

namespace Elysium.Intelligence.Application.Notifications;

public interface INotificationProvider
{
    string ProviderName { get; }

    Task<NotificationAttempt> SendAsync(
        NotificationMessage message,
        CancellationToken cancellationToken);
}
