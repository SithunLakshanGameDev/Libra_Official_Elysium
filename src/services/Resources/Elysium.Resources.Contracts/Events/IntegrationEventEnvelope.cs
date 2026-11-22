namespace Elysium.Resources.Contracts.Events;

public sealed class IntegrationEventEnvelope<TPayload>
{
    public Guid MessageId { get; init; }

    public string EventType { get; init; } = string.Empty;

    public int EventVersion { get; init; }

    public DateTime OccurredAtUtc { get; init; }

    public Guid CorrelationId { get; init; }

    public Guid? CausationId { get; init; }

    public string Producer { get; init; } = string.Empty;

    public TPayload Payload { get; init; } = default!;
}