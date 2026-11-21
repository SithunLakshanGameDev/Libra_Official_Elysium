namespace Elysium.Assistance.Domain.AssistanceRequests.Escalations;

public sealed class AssistanceRequestEscalation
{
    private AssistanceRequestEscalation()
    {
    }

    public AssistanceRequestEscalation(
        Guid assistanceRequestId,
        EscalationPriority priority,
        string reason,
        Guid escalatedByUserId,
        DateTime escalatedAtUtc)
    {
        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Escalation priority is invalid.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "An escalation reason is required.",
                nameof(reason));
        }

        if (reason.Trim().Length > 1000)
        {
            throw new ArgumentException(
                "Escalation reason must not exceed " +
                "1,000 characters.",
                nameof(reason));
        }

        if (escalatedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Escalation actor user ID is required.",
                nameof(escalatedByUserId));
        }

        EnsureUtc(escalatedAtUtc);

        Id = Guid.NewGuid();
        AssistanceRequestId = assistanceRequestId;
        Priority = priority;
        Reason = reason.Trim();
        EscalatedByUserId = escalatedByUserId;
        EscalatedAtUtc = escalatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public EscalationPriority Priority { get; private set; }

    public string Reason { get; private set; } =
        string.Empty;

    public Guid EscalatedByUserId { get; private set; }

    public DateTime EscalatedAtUtc { get; private set; }

    public Guid? ResolvedByUserId { get; private set; }

    public DateTime? ResolvedAtUtc { get; private set; }

    public string? Resolution { get; private set; }

    public bool IsResolved =>
        ResolvedAtUtc.HasValue;

    public void Resolve(
        Guid resolvedByUserId,
        string resolution,
        DateTime resolvedAtUtc)
    {
        if (IsResolved)
        {
            throw new InvalidOperationException(
                "The escalation has already been resolved.");
        }

        if (resolvedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Resolution actor user ID is required.",
                nameof(resolvedByUserId));
        }

        if (string.IsNullOrWhiteSpace(resolution))
        {
            throw new ArgumentException(
                "An escalation resolution is required.",
                nameof(resolution));
        }

        if (resolution.Trim().Length > 1000)
        {
            throw new ArgumentException(
                "Escalation resolution must not exceed " +
                "1,000 characters.",
                nameof(resolution));
        }

        EnsureUtc(resolvedAtUtc);

        if (resolvedAtUtc < EscalatedAtUtc)
        {
            throw new ArgumentException(
                "Resolution time cannot be earlier than " +
                "the escalation time.",
                nameof(resolvedAtUtc));
        }

        ResolvedByUserId = resolvedByUserId;
        ResolvedAtUtc = resolvedAtUtc;
        Resolution = resolution.Trim();
    }

    private static void EnsureUtc(DateTime value)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "The timestamp must use UTC.",
                nameof(value));
        }
    }
}