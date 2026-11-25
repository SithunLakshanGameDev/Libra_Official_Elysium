using Elysium.Assistance.Domain.IntegrationEvents;
using MassTransit;

namespace Elysium.Assistance.Infrastructure.Messaging;

public sealed class RabbitMqOutboxPublisher
    : IOutboxPublisher
{
    private readonly IPublishEndpoint
        _publishEndpoint;

    public RabbitMqOutboxPublisher(
        IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint =
            publishEndpoint;
    }

    public async Task PublishAsync(
        OutboxMessage message,
        CancellationToken cancellationToken)
    {
        await _publishEndpoint.Publish(
            new PublishedOutboxMessage(
                message.EventId,
                message.EventType,
                message.EventVersion,
                message.PayloadJson,
                message.CorrelationId,
                message.Producer,
                message.OccurredAtUtc),
            cancellationToken);
    }
}