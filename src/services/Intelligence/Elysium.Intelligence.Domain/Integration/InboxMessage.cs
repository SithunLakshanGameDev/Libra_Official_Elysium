namespace Elysium.Intelligence.Domain.Integration;

public sealed class InboxMessage
{
    public const int MaxEventTypeLength = 200;
    public const int MaxConsumerNameLength = 128;

    private InboxMessage()
    {
    }

    public InboxMessage(Guid messageId, string eventType, int eventVersion, string consumerName)
    {
        if (messageId == Guid.Empty)
        {
            throw new ArgumentException("Message ID is required.", nameof(messageId));
        }

        if (eventVersion < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(eventVersion), "Event version must be at least 1.");
        }

        Id = Guid.NewGuid();
        MessageId = messageId;
        EventType = Required(eventType, MaxEventTypeLength, nameof(eventType));
        EventVersion = eventVersion;
        ConsumerName = Required(consumerName, MaxConsumerNameLength, nameof(consumerName));
        ReceivedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid MessageId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public int EventVersion { get; private set; }

    public string ConsumerName { get; private set; } = string.Empty;

    public DateTime ReceivedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    private static string Required(string value, int maximumLength, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A value is required.", parameterName);
        }

        var normalized = value.Trim();
        if (normalized.Length > maximumLength)
        {
            throw new ArgumentException($"The value must be {maximumLength} characters or fewer.", parameterName);
        }

        return normalized;
    }
}
