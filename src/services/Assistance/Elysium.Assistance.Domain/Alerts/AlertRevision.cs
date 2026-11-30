namespace Elysium.Assistance.Domain.Alerts;

public sealed class AlertRevision
{
    private AlertRevision()
    {
    }

    public AlertRevision(
        Guid alertId,
        Guid changedByUserId,
        string changeSummary,
        string snapshotJson)
    {
        if (alertId == Guid.Empty)
        {
            throw new ArgumentException(
                "Alert ID is required.",
                nameof(alertId));
        }

        if (changedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(changedByUserId));
        }

        if (string.IsNullOrWhiteSpace(changeSummary))
        {
            throw new ArgumentException(
                "Change summary is required.",
                nameof(changeSummary));
        }

        if (string.IsNullOrWhiteSpace(snapshotJson))
        {
            throw new ArgumentException(
                "Snapshot JSON is required.",
                nameof(snapshotJson));
        }

        Id = Guid.NewGuid();
        AlertId = alertId;
        ChangedByUserId = changedByUserId;
        ChangedAtUtc = DateTime.UtcNow;
        ChangeSummary = changeSummary.Trim();
        SnapshotJson = snapshotJson;
    }

    public Guid Id { get; private set; }

    public Guid AlertId { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public DateTime ChangedAtUtc { get; private set; }

    public string ChangeSummary { get; private set; } = string.Empty;

    public string SnapshotJson { get; private set; } = string.Empty;
}