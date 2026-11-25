namespace Elysium.Assistance.Domain.IntegrationEvents;

public sealed class InboxMessage
{
    private InboxMessage()
    {
    }

    public InboxMessage(
        Guid messageId,
        string eventType,
        int eventVersion,
        Guid correlationId,
        Guid causationId,
        string consumerName,
        DateTime receivedAtUtc)
    {
        Id = Guid.NewGuid();

        MessageId = messageId;
        EventType = eventType;
        EventVersion = eventVersion;
        CorrelationId = correlationId;
        CausationId = causationId;
        ConsumerName = consumerName;
        ReceivedAtUtc = receivedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid MessageId { get; private set; }

    public string EventType { get; private set; } =
        string.Empty;

    public int EventVersion { get; private set; }

    public Guid CorrelationId { get; private set; }

    public Guid CausationId { get; private set; }

    public string ConsumerName { get; private set; } =
        string.Empty;

    public DateTime ReceivedAtUtc { get; private set; }

    public DateTime? ProcessedAtUtc { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void MarkProcessed(
        DateTime processedAtUtc)
    {
        ProcessedAtUtc = processedAtUtc;
        LastError = null;
    }

    public void RecordFailure(
        string error)
    {
        AttemptCount++;

        LastError =
            error.Length > 2000
                ? error[..2000]
                : error;
    }
}
