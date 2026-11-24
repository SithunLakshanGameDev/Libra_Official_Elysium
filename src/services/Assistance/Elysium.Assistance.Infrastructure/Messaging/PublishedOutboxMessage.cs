namespace
    Elysium.Assistance.Infrastructure.Messaging;

public sealed record PublishedOutboxMessage(
    Guid EventId,
    string EventType,
    int EventVersion,
    string PayloadJson,
    string CorrelationId,
    string Producer,
    DateTime OccurredAtUtc);