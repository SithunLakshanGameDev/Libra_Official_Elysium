using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum AssignmentStatus { Assigned = 0, Accepted = 1, Declined = 2, Completed = 3, Cancelled = 4 }

public class TaskAssignment : Entity
{
    private TaskAssignment() { } // EF Core

    public TaskAssignment(Guid taskId, Guid volunteerId, Guid assignedByUserId)
    { TaskId = taskId; VolunteerId = volunteerId; AssignedByUserId = assignedByUserId; }

    public Guid TaskId { get; private set; }
    public Guid VolunteerId { get; private set; }
    public Guid AssignedByUserId { get; private set; }
    public AssignmentStatus Status { get; private set; } = AssignmentStatus.Assigned;
    public DateTime AssignedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; private set; }
    public string? DeclineReason { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public Guid? CompletedByUserId { get; private set; }
    public string? CompletionNotes { get; private set; }

    /// <summary>Metadata only (e.g. photo reference or document link) - the file itself is stored elsewhere.</summary>
    public string? CompletionEvidenceReference { get; private set; }

    public void Accept()
    {
        Require(AssignmentStatus.Assigned, "accepted");
        Status = AssignmentStatus.Accepted; RespondedAtUtc = DateTime.UtcNow; Touch();
    }

    public void Decline(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("A reason is required to decline.");
        Require(AssignmentStatus.Assigned, "declined");
        Status = AssignmentStatus.Declined; RespondedAtUtc = DateTime.UtcNow; DeclineReason = reason.Trim(); Touch();
    }

    public void Complete(Guid completedByUserId, string? notes, string? evidenceReference)
    {
        Require(AssignmentStatus.Accepted, "completed");
        Status = AssignmentStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
        CompletedByUserId = completedByUserId;
        CompletionNotes = notes?.Trim();
        CompletionEvidenceReference = evidenceReference?.Trim();
        Touch();
    }

    public void Cancel()
    {
        if (Status is not (AssignmentStatus.Assigned or AssignmentStatus.Accepted))
            throw new InvalidStateException($"A {Status} assignment cannot be cancelled.");
        Status = AssignmentStatus.Cancelled; Touch();
    }

    private void Require(AssignmentStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidStateException($"Assignment cannot be {action} while it is {Status} (expected {expected}).");
    }
}
