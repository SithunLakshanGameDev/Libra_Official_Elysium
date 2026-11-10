namespace Elysium.Assistance.Domain.AssistanceRequests;

public sealed class AssistanceRequestStatusHistory
{
    private AssistanceRequestStatusHistory()
    {
    }

    public AssistanceRequestStatusHistory(
        Guid assistanceRequestId,
        AssistanceRequestStatus fromStatus,
        AssistanceRequestStatus toStatus,
        Guid changedByUserId,
        string? reason = null)
    {
        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (changedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Actor user ID is required.",
                nameof(changedByUserId));
        }

        Id = Guid.NewGuid();
        AssistanceRequestId = assistanceRequestId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Reason = reason?.Trim();
        ChangedByUserId = changedByUserId;
        ChangedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public AssistanceRequestStatus FromStatus { get; private set; }

    public AssistanceRequestStatus ToStatus { get; private set; }

    public string? Reason { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public DateTime ChangedAtUtc { get; private set; }
}