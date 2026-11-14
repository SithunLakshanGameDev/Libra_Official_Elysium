namespace Elysium.Intelligence.Domain.Auditing;

public sealed class AuditRecord
{
    private AuditRecord()
    {
    }

    public AuditRecord(
        Guid actorId,
        string action,
        string subjectType,
        Guid subjectId,
        string payloadSummary,
        string? correlationId = null)
    {
        if (actorId == Guid.Empty)
        {
            throw new ArgumentException("Actor ID is required.", nameof(actorId));
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            throw new ArgumentException("Action is required.", nameof(action));
        }

        if (string.IsNullOrWhiteSpace(subjectType))
        {
            throw new ArgumentException("Subject type is required.", nameof(subjectType));
        }

        if (subjectId == Guid.Empty)
        {
            throw new ArgumentException("Subject ID is required.", nameof(subjectId));
        }

        if (string.IsNullOrWhiteSpace(payloadSummary))
        {
            throw new ArgumentException("Payload summary is required.", nameof(payloadSummary));
        }

        Id = Guid.NewGuid();
        ActorId = actorId;
        Action = action.Trim();
        SubjectType = subjectType.Trim();
        SubjectId = subjectId;
        PayloadSummary = payloadSummary.Trim();
        CorrelationId = string.IsNullOrWhiteSpace(correlationId) ? null : correlationId.Trim();
        OccurredAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid ActorId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string SubjectType { get; private set; } = string.Empty;

    public Guid SubjectId { get; private set; }

    public string PayloadSummary { get; private set; } = string.Empty;

    public string? CorrelationId { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}
