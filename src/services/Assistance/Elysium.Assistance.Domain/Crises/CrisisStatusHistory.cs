namespace Elysium.Assistance.Domain.Crises;

public sealed class CrisisStatusHistory
{
    private CrisisStatusHistory()
    {
    }

    public CrisisStatusHistory(
        Guid crisisId,
        CrisisStatus fromStatus,
        CrisisStatus toStatus,
        Guid changedByUserId,
        string? reason = null)
    {
        if (crisisId == Guid.Empty)
        {
            throw new ArgumentException(
                "Crisis ID is required.",
                nameof(crisisId));
        }

        if (changedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(changedByUserId));
        }

        Id = Guid.NewGuid();
        CrisisId = crisisId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Reason = reason?.Trim();
        ChangedByUserId = changedByUserId;
        ChangedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid CrisisId { get; private set; }

    public CrisisStatus FromStatus { get; private set; }

    public CrisisStatus ToStatus { get; private set; }

    public string? Reason { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public DateTime ChangedAtUtc { get; private set; }
}