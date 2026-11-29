using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum AssignmentStatus
{
    PendingConfirmation = 0,
    Confirmed = 1,
    Rejected = 2,
    InfoRequested = 3,
    Cancelled = 4,
    Attended = 5,
    NoShow = 6,
    Completed = 7
}

public static class AssignmentStatusRules
{
    public static readonly AssignmentStatus[] HoldsSeat =
    [
        AssignmentStatus.PendingConfirmation,
        AssignmentStatus.Confirmed,
        AssignmentStatus.InfoRequested
    ];

    public static readonly AssignmentStatus[] ActiveForVolunteer =
    [
        AssignmentStatus.PendingConfirmation,
        AssignmentStatus.Confirmed,
        AssignmentStatus.InfoRequested
    ];

    public static readonly AssignmentStatus[] Terminal =
    [
        AssignmentStatus.Rejected,
        AssignmentStatus.Cancelled,
        AssignmentStatus.Attended,
        AssignmentStatus.NoShow,
        AssignmentStatus.Completed
    ];
}

public class TaskAssignment : Entity
{
    private TaskAssignment() { } // EF Core

    public TaskAssignment(Guid taskId, Guid volunteerId, Guid assignedByUserId, string? reference = null)
    {
        TaskId = taskId;
        VolunteerId = volunteerId;
        AssignedByUserId = assignedByUserId;
        Reference = reference ?? GenerateReference();
    }

    public Guid TaskId { get; private set; }
    public Guid VolunteerId { get; private set; }
    public Guid AssignedByUserId { get; private set; }
    public string Reference { get; private set; } = string.Empty;
    public AssignmentStatus Status { get; private set; } = AssignmentStatus.PendingConfirmation;
    public DateTime AssignedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; private set; }
    public string? DeclineReason { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public Guid? CompletedByUserId { get; private set; }
    public string? CompletionNotes { get; private set; }
    public string? CompletionEvidenceReference { get; private set; }

    public string? CancelReason { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public Guid? CancelledByUserId { get; private set; }
    public string? Feedback { get; private set; }
    public Guid? AttendanceRecordedByUserId { get; private set; }

    public static string GenerateReference() =>
        $"VA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    public void Confirm()
    {
        Require(AssignmentStatus.PendingConfirmation, "confirmed");
        Status = AssignmentStatus.Confirmed;
        RespondedAtUtc = DateTime.UtcNow;
        Touch();
    }

    /// <summary>Legacy volunteer accept on coordinator-assigned work.</summary>
    public void Accept()
    {
        if (Status is AssignmentStatus.PendingConfirmation or AssignmentStatus.InfoRequested)
        {
            Status = AssignmentStatus.Confirmed;
            RespondedAtUtc = DateTime.UtcNow;
            Touch();
            return;
        }
        Require(AssignmentStatus.PendingConfirmation, "accepted");
    }

    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("A reason is required.");
        if (Status is not (AssignmentStatus.PendingConfirmation or AssignmentStatus.InfoRequested or AssignmentStatus.Confirmed))
            throw new InvalidStateException($"A {Status} assignment cannot be rejected.");
        Status = AssignmentStatus.Rejected;
        RespondedAtUtc = DateTime.UtcNow;
        DeclineReason = reason.Trim();
        Touch();
    }

    public void Decline(string reason) => Reject(reason);

    public void RequestInfo(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) throw new DomainException("A message is required.");
        Require(AssignmentStatus.PendingConfirmation, "info requested on");
        Status = AssignmentStatus.InfoRequested;
        DeclineReason = message.Trim();
        RespondedAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void RecordAttendance(bool attended, Guid recordedByUserId)
    {
        Require(AssignmentStatus.Confirmed, "attendance recorded on");
        Status = attended ? AssignmentStatus.Attended : AssignmentStatus.NoShow;
        AttendanceRecordedByUserId = recordedByUserId;
        RespondedAtUtc = DateTime.UtcNow;
        Touch();
    }

    public void Complete(Guid completedByUserId, string? notes, string? evidenceReference, string? feedback = null)
    {
        if (Status is not (AssignmentStatus.Confirmed or AssignmentStatus.Attended))
            throw new InvalidStateException($"A {Status} assignment cannot be completed.");
        Status = AssignmentStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
        CompletedByUserId = completedByUserId;
        CompletionNotes = notes?.Trim();
        CompletionEvidenceReference = evidenceReference?.Trim();
        Feedback = feedback?.Trim();
        Touch();
    }

    public void Cancel(Guid? cancelledByUserId, string? reason)
    {
        if (Status is AssignmentStatus.Completed or AssignmentStatus.Attended or AssignmentStatus.NoShow)
            throw new InvalidStateException($"A {Status} assignment cannot be cancelled.");
        if (Status == AssignmentStatus.Cancelled)
            return;
        Status = AssignmentStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
        CancelledByUserId = cancelledByUserId;
        CancelReason = reason?.Trim();
        Touch();
    }

    private void Require(AssignmentStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidStateException($"Assignment cannot be {action} while it is {Status} (expected {expected}).");
    }
}