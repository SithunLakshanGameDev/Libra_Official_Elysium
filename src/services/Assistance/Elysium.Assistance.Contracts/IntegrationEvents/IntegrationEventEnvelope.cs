namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record IntegrationEventEnvelope<TPayload>(
    Guid MessageId,
    string EventType,
    int EventVersion,
    DateTime OccurredAtUtc,
    Guid CorrelationId,
    Guid CausationId,
    string Producer,
    TPayload Payload);