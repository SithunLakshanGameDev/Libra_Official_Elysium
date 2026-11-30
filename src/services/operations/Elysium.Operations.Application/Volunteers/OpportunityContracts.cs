using System.ComponentModel.DataAnnotations;
using Elysium.Operations.Domain.Volunteers;

namespace Elysium.Operations.Application.Volunteers;

public record UpsertOpportunityRequest(
    [Required, StringLength(200)] string Title,
    [StringLength(2000)] string? Description,
    [StringLength(100)] string? Category,
    TaskPriority Priority,
    [Range(1, 1000)] int Capacity,
    Guid? RequiredSkillId,
    IReadOnlyList<Guid>? RequiredSkillIds,
    Guid? ShelterId,
    DateTime StartUtc,
    DateTime EndUtc,
    [StringLength(200)] string? LocationName,
    double? Latitude,
    double? Longitude,
    [StringLength(2000)] string? ReportingInstructions,
    Guid? OrganisationId,
    Guid? CrisisId,
    OpportunitySource Source = OpportunitySource.Coordinator);

public record OpportunitySummaryDto(
    Guid Id,
    string Title,
    string? Category,
    string Priority,
    int Capacity,
    int HeldCount,
    int AvailableSeats,
    DateTime StartUtc,
    DateTime EndUtc,
    string PublishStatus,
    string? LocationName,
    Guid? ShelterId,
    Guid? RequiredSkillId);

public record OpportunityDetailDto(
    Guid Id,
    string Title,
    string? Description,
    string? Category,
    string Priority,
    int Capacity,
    int HeldCount,
    DateTime StartUtc,
    DateTime EndUtc,
    string PublishStatus,
    string Source,
    string? LocationName,
    double? Latitude,
    double? Longitude,
    string? ReportingInstructions,
    Guid? RequiredSkillId,
    IReadOnlyList<Guid> RequiredSkillIds,
    Guid? ShelterId,
    Guid? OrganisationId,
    Guid? CrisisId,
    Guid? CoordinatorUserId,
    string? LegacyStatus);

public record CancelAssignmentRequest([Required, StringLength(500)] string Reason);
public record AttendanceRequest(bool Attended);
public record CompleteAssignmentRequest(
    [StringLength(1000)] string? Notes,
    [StringLength(500)] string? EvidenceReference,
    [StringLength(1000)] string? Feedback);
public record RequestInfoRequest([Required, StringLength(500)] string Message);

public class OpportunityQuery
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }
    public TaskPriority? Priority { get; set; }
    /// <summary>When true, only opportunities with available seats and future start.</summary>
    public bool? AvailableOnly { get; set; }
    public OpportunityPublishStatus? PublishStatus { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}

public class OpportunityAssignmentQuery
{
    public AssignmentStatus? Status { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 50;
}