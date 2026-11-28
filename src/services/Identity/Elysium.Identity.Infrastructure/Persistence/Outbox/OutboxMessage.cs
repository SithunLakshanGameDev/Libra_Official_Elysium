namespace Elysium.Identity.Infrastructure.Persistence.Outbox;

public sealed class OutboxMessage
{
    public Guid MessageId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public int EventVersion { get; set; } = 1;

    public DateTimeOffset OccurredAtUtc { get; set; }

    public Guid CorrelationId { get; set; }

    public Guid? CausationId { get; set; }

    public string Producer { get; set; } = "IdentityService";

    public string Payload { get; set; } = string.Empty;

    public DateTimeOffset? PublishedAtUtc { get; set; }

    public int PublishAttempts { get; set; }
}