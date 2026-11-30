namespace Elysium.Assistance.Domain.Crises;

public sealed class Crisis
{
    private Crisis() { }

    public Crisis(
        string name,
        string description,
        CrisisCategory category,
        CrisisSeverity severity,
        DateTime startedAtUtc,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Crisis name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Crisis description is required.", nameof(description));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException("Creator user ID is required.", nameof(createdByUserId));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description.Trim();
        Category = category;
        Severity = severity;
        Status = CrisisStatus.Monitoring;
        StartedAtUtc = EnsureUtc(startedAtUtc);
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
        CreatedByUserId = createdByUserId;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public CrisisCategory Category { get; private set; }

    public CrisisSeverity Severity { get; private set; }

    public CrisisStatus Status { get; private set; }

    public DateTime StartedAtUtc { get; private set; }

    public DateTime? EndedAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public CrisisStatusHistory TransitionStatus(
        CrisisStatus toStatus,
        Guid changedByUserId,
        string? reason = null)
    {
        if (changedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(changedByUserId));
        }

        if (Status == toStatus)
        {
            throw new InvalidOperationException(
                "The incident is already in the requested status.");
        }

        if (Status is CrisisStatus.Resolved or CrisisStatus.Archived)
        {
            throw new InvalidOperationException(
                $"A {Status} incident cannot change status.");
        }

        var fromStatus = Status;
        Status = toStatus;
        UpdatedAtUtc = DateTime.UtcNow;

        if (toStatus is CrisisStatus.Resolved or CrisisStatus.Archived)
        {
            EndedAtUtc = UpdatedAtUtc;
        }
        else if (toStatus == CrisisStatus.Active)
        {
            EndedAtUtc = null;
        }

        return new CrisisStatusHistory(
            Id,
            fromStatus,
            toStatus,
            changedByUserId,
            reason);
    }

    public void UpdateDetails(
        string name,
        string description,
        CrisisCategory category,
        CrisisSeverity severity,
        DateTime startedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Crisis name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Crisis description is required.",
                nameof(description));
        }

        Name = name.Trim();
        Description = description.Trim();
        Category = category;
        Severity = severity;
        StartedAtUtc = EnsureUtc(startedAtUtc);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (Status is CrisisStatus.Resolved or CrisisStatus.Archived)
        {
            throw new InvalidOperationException(
                $"A {Status} crisis cannot be activated.");
        }

        Status = CrisisStatus.Active;
        EndedAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static DateTime EnsureUtc(DateTime value)
    {
        return value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
    }
}