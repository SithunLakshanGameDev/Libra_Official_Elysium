using System.ComponentModel.DataAnnotations;
using Elysium.Operations.Domain.Volunteers;

namespace Elysium.Operations.Application.Volunteers;

public record CreateTaskRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(2000)] string? Description,
    Guid? RequiredSkillId,
    Guid? ShelterId,
    DateTime StartUtc,
    DateTime EndUtc);

public record AssignVolunteerRequest(Guid VolunteerId);

public record CompleteTaskRequest(
    [StringLength(1000)] string? Notes,
    [StringLength(500)] string? EvidenceReference,
    [StringLength(1000)] string? Feedback);

public record AssignmentDto(
    Guid Id, Guid TaskId, Guid VolunteerId, string Status, Guid AssignedByUserId, DateTime AssignedAtUtc,
    DateTime? RespondedAtUtc, string? DeclineReason, DateTime? CompletedAtUtc, Guid? CompletedByUserId,
    string? CompletionNotes, string? CompletionEvidenceReference,
    string Reference, string? CancelReason, DateTime? CancelledAtUtc, Guid? CancelledByUserId,
    string? Feedback, Guid? AttendanceRecordedByUserId);

public record TaskDto(
    Guid Id, string Title, string? Description, Guid? RequiredSkillId, Guid? ShelterId,
    DateTime StartUtc, DateTime EndUtc, string Status, AssignmentDto? CurrentAssignment);

public record MyAssignmentDto(
    AssignmentDto Assignment, string TaskTitle, DateTime StartUtc, DateTime EndUtc, string? Category, string Reference);

public class TaskQuery
{
    public VolunteerTaskStatus? Status { get; set; }
    public Guid? ShelterId { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}