using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests;
using Elysium.Assistance.Contracts.Common;

namespace Elysium.Assistance.Application.AssistanceRequests.Services;

public interface IAssistanceRequestService
{
    Task<SubmissionResult> SubmitAsync(
        SubmitAssistanceRequestRequest request,
        Guid requesterUserId,
        CancellationToken cancellationToken);

    Task<RequestDetailsResult> GetByIdAsync(
    Guid requestId,
    AssistanceRequestAccessContext accessContext,
    CancellationToken cancellationToken);

    Task<PagedResponse<AssistanceRequestSummaryResponse>>
        ListAsync(
            ListAssistanceRequestsRequest request,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken);

    Task<RequestHistoryResult> GetHistoryAsync(
    Guid requestId,
    AssistanceRequestAccessContext accessContext,
    CancellationToken cancellationToken);
}