namespace Elysium.Assistance.Domain.IntegrationEvents;

public sealed class OutboxMessage
{
    public const int MaxEventTypeLength = 200;
    public const int MaxCorrelationIdLength = 100;
    public const int MaxProducerLength = 100;
    public const int MaxLastErrorLength = 2000;

    private OutboxMessage()
    {
    }

    public OutboxMessage(
        Guid eventId,
        string eventType,
        int eventVersion,
        string payloadJson,
        string correlationId,
        string producer,
        DateTime occurredAtUtc)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException(
                "Event ID is required.",
                nameof(eventId));
        }

        if (eventVersion < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(eventVersion),
                "Event version must be at least 1.");
        }

        EventType = NormalizeRequired(
            eventType,
            MaxEventTypeLength,
            nameof(eventType));

        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            throw new ArgumentException(
                "Event payload is required.",
                nameof(payloadJson));
        }

        CorrelationId = NormalizeRequired(
            correlationId,
            MaxCorrelationIdLength,
            nameof(correlationId));

        Producer = NormalizeRequired(
            producer,
            MaxProducerLength,
            nameof(producer));

        EnsureUtc(occurredAtUtc, nameof(occurredAtUtc));

        Id = Guid.NewGuid();
        EventId = eventId;
        EventVersion = eventVersion;
        PayloadJson = payloadJson;
        OccurredAtUtc = occurredAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid EventId { get; private set; }

    public string EventType { get; private set; } =
        string.Empty;

    public int EventVersion { get; private set; }

    public string PayloadJson { get; private set; } =
        string.Empty;

    public string CorrelationId { get; private set; } =
        string.Empty;

    public string Producer { get; private set; } =
        string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime? PublishedAtUtc { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public bool IsPublished =>
        PublishedAtUtc.HasValue;

    public void RecordAttempt(
        string? error)
    {
        AttemptCount++;

        LastError = string.IsNullOrWhiteSpace(error)
            ? null
            : NormalizeRequired(
                error,
                MaxLastErrorLength,
                nameof(error));
    }

    public void MarkPublished(
        DateTime publishedAtUtc)
    {
        if (IsPublished)
        {
            throw new InvalidOperationException(
                "The outbox message has already been published.");
        }

        EnsureUtc(
            publishedAtUtc,
            nameof(publishedAtUtc));

        if (publishedAtUtc < OccurredAtUtc)
        {
            throw new ArgumentException(
                "Published time cannot be earlier than " +
                "the event occurrence time.",
                nameof(publishedAtUtc));
        }

        PublishedAtUtc = publishedAtUtc;
        LastError = null;
    }

    private static string NormalizeRequired(
        string value,
        int maximumLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "A value is required.",
                parameterName);
        }

        var normalized = value.Trim();

        if (normalized.Length > maximumLength)
        {
            throw new ArgumentException(
                $"The value must not exceed " +
                $"{maximumLength} characters.",
                parameterName);
        }

        return normalized;
    }

    private static void EnsureUtc(
        DateTime value,
        string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "The timestamp must use UTC.",
                parameterName);
        }
    }
}