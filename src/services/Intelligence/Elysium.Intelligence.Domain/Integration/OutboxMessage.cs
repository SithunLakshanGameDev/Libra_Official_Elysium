namespace Elysium.Intelligence.Domain.Integration;

public sealed class OutboxMessage
{
    public const int MaxAttempts = 5;
    public const int MaxEventTypeLength = 200;
    public const int MaxCorrelationIdLength = 100;
    public const int MaxProducerLength = 100;
    public const int MaxLastErrorLength = 500;

    private OutboxMessage()
    {
    }

    public OutboxMessage(
        Guid messageId,
        string eventType,
        int eventVersion,
        string payloadJson,
        string correlationId,
        string producer,
        DateTime occurredAtUtc)
    {
        if (messageId == Guid.Empty)
        {
            throw new ArgumentException("Message ID is required.", nameof(messageId));
        }

        if (eventVersion < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(eventVersion), "Event version must be at least 1.");
        }

        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            throw new ArgumentException("Event payload is required.", nameof(payloadJson));
        }

        Id = Guid.NewGuid();
        MessageId = messageId;
        EventType = Required(eventType, MaxEventTypeLength, nameof(eventType));
        EventVersion = eventVersion;
        PayloadJson = payloadJson;
        CorrelationId = Required(correlationId, MaxCorrelationIdLength, nameof(correlationId));
        Producer = Required(producer, MaxProducerLength, nameof(producer));
        OccurredAtUtc = AsUtc(occurredAtUtc);
    }

    public Guid Id { get; private set; }

    public Guid MessageId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public int EventVersion { get; private set; }

    public string PayloadJson { get; private set; } = string.Empty;

    public string CorrelationId { get; private set; } = string.Empty;

    public string Producer { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime? PublishedAtUtc { get; private set; }

    public DateTime? DeadLetteredAtUtc { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void MarkPublished(DateTime publishedAtUtc)
    {
        if (PublishedAtUtc is not null)
        {
            return;
        }

        PublishedAtUtc = AsUtc(publishedAtUtc);
        LastError = null;
    }

    public void RecordFailure(string? error)
    {
        if (PublishedAtUtc is not null || DeadLetteredAtUtc is not null)
        {
            return;
        }

        AttemptCount++;
        var text = string.IsNullOrWhiteSpace(error)
            ? "The broker did not accept the event."
            : error.Trim();
        LastError = text.Length <= MaxLastErrorLength ? text : text[..MaxLastErrorLength];
        if (AttemptCount >= MaxAttempts)
        {
            DeadLetteredAtUtc = DateTime.UtcNow;
        }
    }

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

    private static DateTime AsUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Local
            ? value.ToUniversalTime()
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }
}
