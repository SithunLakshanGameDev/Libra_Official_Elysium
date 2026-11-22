namespace Elysium.Resources.Domain.Integration;

public sealed class ProcessedInboxMessage
{
    private ProcessedInboxMessage()
    {
    }

    public ProcessedInboxMessage(Guid messageId, string eventType)
    {
        if (messageId == Guid.Empty)
        {
            throw new ArgumentException("Message ID is required.", nameof(messageId));
        }

        if (string.IsNullOrWhiteSpace(eventType))
        {
            throw new ArgumentException("Event type is required.", nameof(eventType));
        }

        MessageId = messageId;
        EventType = eventType.Trim();
        ProcessedAtUtc = DateTime.UtcNow;
    }

    public Guid MessageId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public DateTime ProcessedAtUtc { get; private set; }
}