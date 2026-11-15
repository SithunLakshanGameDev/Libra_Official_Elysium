namespace Elysium.Resources.Domain.Integration;

public sealed class IntegrationOutboxMessage
{
    private IntegrationOutboxMessage()
    {
    }

    public IntegrationOutboxMessage(
        Guid messageId,
        string eventType,
        int eventVersion,
        string payloadJson,
        Guid correlationId,
        Guid? causationId,
        string producer)
    {
        if (messageId == Guid.Empty)
        {
            throw new ArgumentException("Message ID is required.", nameof(messageId));
        }

        if (string.IsNullOrWhiteSpace(eventType))
        {
            throw new ArgumentException("Event type is required.", nameof(eventType));
        }

        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            throw new ArgumentException("Payload is required.", nameof(payloadJson));
        }

        if (correlationId == Guid.Empty)
        {
            throw new ArgumentException("Correlation ID is required.", nameof(correlationId));
        }

        Id = Guid.NewGuid();
        MessageId = messageId;
        EventType = eventType.Trim();
        EventVersion = eventVersion;
        PayloadJson = payloadJson;
        CorrelationId = correlationId;
        CausationId = causationId;
        Producer = producer.Trim();
        OccurredAtUtc = DateTime.UtcNow;
        Published = false;
    }

    public Guid Id { get; private set; }

    public Guid MessageId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public int EventVersion { get; private set; }

    public string PayloadJson { get; private set; } = string.Empty;

    public Guid CorrelationId { get; private set; }

    public Guid? CausationId { get; private set; }

    public string Producer { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public bool Published { get; private set; }

    public void MarkPublished()
    {
        Published = true;
    }
}