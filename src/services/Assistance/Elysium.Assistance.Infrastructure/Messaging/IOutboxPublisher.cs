using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Infrastructure.Messaging;

public interface IOutboxPublisher
{
    Task PublishAsync(
        OutboxMessage message,
        CancellationToken cancellationToken);
}