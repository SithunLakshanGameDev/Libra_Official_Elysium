using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Application.Common;

public interface IIntegrationEventSerializer
{
    string Serialize<TEvent>(
        TEvent integrationEvent);
}

public static class IntegrationEventSerializerExtensions
{
    /// <summary>
    /// Serialises the envelope and wraps it in an outbox message that
    /// carries the envelope's identity and routing metadata.
    /// </summary>
    public static OutboxMessage CreateOutboxMessage<TPayload>(
        this IIntegrationEventSerializer serializer,
        IntegrationEventEnvelope<TPayload> envelope)
    {
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentNullException.ThrowIfNull(envelope);

        return new OutboxMessage(
            eventId: envelope.MessageId,
            eventType: envelope.EventType,
            eventVersion: envelope.EventVersion,
            payloadJson: serializer.Serialize(envelope),
            correlationId: envelope.CorrelationId.ToString(),
            producer: envelope.Producer,
            occurredAtUtc: envelope.OccurredAtUtc);
    }
}
