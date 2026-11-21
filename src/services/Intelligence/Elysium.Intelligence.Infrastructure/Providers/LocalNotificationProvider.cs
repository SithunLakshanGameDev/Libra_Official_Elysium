using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Domain.Notifications;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class LocalNotificationProvider : INotificationProvider
{
    public string ProviderName => "local";

    public Task<NotificationAttempt> SendAsync(
        NotificationMessage message,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(message);

        var attempt = new NotificationAttempt(
            message.Channel,
            message.Recipient,
            NotificationDeliveryStatus.Sent,
            ProviderName,
            attemptCount: 1,
            message.SubjectType,
            message.SubjectId,
            message.PayloadSummary);

        return Task.FromResult(attempt);
    }
}
