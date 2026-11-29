namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record IntegrationEventEnvelope<TPayload>
{
    public IntegrationEventEnvelope(
        Guid MessageId,
        string EventType,
        int EventVersion,
        DateTime OccurredAtUtc,
        Guid CorrelationId,
        Guid CausationId,
        string Producer,
        TPayload Payload)
    {
        if (MessageId == Guid.Empty)
        {
            throw new ArgumentException("Message ID is required.", nameof(MessageId));
        }

        if (string.IsNullOrWhiteSpace(EventType))
        {
            throw new ArgumentException("Event type is required.", nameof(EventType));
        }

        if (EventVersion < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(EventVersion), "Event version must be at least 1.");
        }

        if (OccurredAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("OccurredAtUtc must use UTC.", nameof(OccurredAtUtc));
        }

        if (CorrelationId == Guid.Empty)
        {
            throw new ArgumentException("Correlation ID is required.", nameof(CorrelationId));
        }

        if (CausationId == Guid.Empty)
        {
            throw new ArgumentException("Causation ID is required.", nameof(CausationId));
        }

        if (string.IsNullOrWhiteSpace(Producer))
        {
            throw new ArgumentException("Producer is required.", nameof(Producer));
        }

        ArgumentNullException.ThrowIfNull(Payload);

        this.MessageId = MessageId;
        this.EventType = EventType;
        this.EventVersion = EventVersion;
        this.OccurredAtUtc = OccurredAtUtc;
        this.CorrelationId = CorrelationId;
        this.CausationId = CausationId;
        this.Producer = Producer;
        this.Payload = Payload;
    }

    public Guid MessageId { get; init; }
    public string EventType { get; init; }
    public int EventVersion { get; init; }
    public DateTime OccurredAtUtc { get; init; }
    public Guid CorrelationId { get; init; }
    public Guid CausationId { get; init; }
    public string Producer { get; init; }
    public TPayload Payload { get; init; }
}
