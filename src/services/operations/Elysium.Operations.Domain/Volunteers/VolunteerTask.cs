using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum VolunteerTaskStatus { Open = 0, Assigned = 1, Accepted = 2, Completed = 3, Cancelled = 4 }

/// <summary>
/// Lifecycle: Open -> Assigned -> Accepted -> Completed.
/// Decline: Assigned -> Open. Cancel: any non-final state -> Cancelled.
/// </summary>
public class VolunteerTask : Entity
{
    private VolunteerTask() { } // EF Core

    public VolunteerTask(string title, string? description, Guid? requiredSkillId, Guid? shelterId,
                         DateTime startUtc, DateTime endUtc, Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Task title is required.");
        if (endUtc <= startUtc) throw new DomainException("Task end must be after start.");
        Title = title.Trim();
        Description = description?.Trim();
        RequiredSkillId = requiredSkillId;
        ShelterId = shelterId;
        StartUtc = startUtc;
        EndUtc = endUtc;
        CreatedByUserId = createdByUserId;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? RequiredSkillId { get; private set; }
    public Guid? ShelterId { get; private set; }
    public DateTime StartUtc { get; private set; }
    public DateTime EndUtc { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public VolunteerTaskStatus Status { get; private set; } = VolunteerTaskStatus.Open;

    public void MarkAssigned() { Require(VolunteerTaskStatus.Open, "assigned"); Status = VolunteerTaskStatus.Assigned; Touch(); }
    public void MarkAccepted() { Require(VolunteerTaskStatus.Assigned, "accepted"); Status = VolunteerTaskStatus.Accepted; Touch(); }
    public void Reopen() { Require(VolunteerTaskStatus.Assigned, "reopened"); Status = VolunteerTaskStatus.Open; Touch(); }
    public void Complete() { Require(VolunteerTaskStatus.Accepted, "completed"); Status = VolunteerTaskStatus.Completed; Touch(); }

    public void Cancel()
    {
        if (Status is VolunteerTaskStatus.Completed or VolunteerTaskStatus.Cancelled)
            throw new InvalidStateException($"A {Status} task cannot be cancelled.");
        Status = VolunteerTaskStatus.Cancelled;
        Touch();
    }

    private void Require(VolunteerTaskStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidStateException($"Task cannot be {action} while it is {Status} (expected {expected}).");
    }
}
