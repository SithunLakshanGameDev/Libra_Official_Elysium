using Elysium.Operations.Application.Shelters;

namespace Elysium.Operations.Application.Volunteers;

public interface IOpportunityService
{
    Task<OpportunityDetailDto> CreateAsync(UpsertOpportunityRequest request, CancellationToken ct = default);
    Task<OpportunityDetailDto> UpdateAsync(Guid id, UpsertOpportunityRequest request, CancellationToken ct = default);
    Task<OpportunityDetailDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<OpportunitySummaryDto>> SearchAsync(OpportunityQuery query, CancellationToken ct = default);

    Task<OpportunityDetailDto> SubmitForReviewAsync(Guid id, CancellationToken ct = default);
    Task<OpportunityDetailDto> PublishAsync(Guid id, CancellationToken ct = default);
    Task<OpportunityDetailDto> CloseAsync(Guid id, CancellationToken ct = default);
    Task<OpportunityDetailDto> ArchiveAsync(Guid id, CancellationToken ct = default);

    Task<AssignmentDto> AcceptAsync(Guid opportunityId, CancellationToken ct = default);
    Task<AssignmentDto> CancelMyAssignmentAsync(Guid assignmentId, CancelAssignmentRequest request, CancellationToken ct = default);

    Task<PagedResult<AssignmentDto>> ListAssignmentsForOpportunityAsync(Guid opportunityId, OpportunityAssignmentQuery query, CancellationToken ct = default);
    Task<AssignmentDto> ConfirmAssignmentAsync(Guid assignmentId, CancellationToken ct = default);
    Task<AssignmentDto> RejectAssignmentAsync(Guid assignmentId, ReasonRequest request, CancellationToken ct = default);
    Task<AssignmentDto> RequestInfoAsync(Guid assignmentId, RequestInfoRequest request, CancellationToken ct = default);
    Task<AssignmentDto> RecordAttendanceAsync(Guid assignmentId, AttendanceRequest request, CancellationToken ct = default);
    Task<AssignmentDto> CompleteAssignmentAsync(Guid assignmentId, CompleteAssignmentRequest request, CancellationToken ct = default);
}