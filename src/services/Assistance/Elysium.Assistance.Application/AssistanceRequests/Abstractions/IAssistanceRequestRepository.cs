using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Application.AssistanceRequests.Abstractions;

public interface IAssistanceRequestRepository
{
    Task<bool> CrisisExistsAsync(
        Guid crisisId,
        CancellationToken cancellationToken);

    Task<bool> OperationalAreaBelongsToCrisisAsync(
        Guid operationalAreaId,
        Guid crisisId,
        CancellationToken cancellationToken);

    Task<bool> ReferenceNumberExistsAsync(
        string referenceNumber,
        CancellationToken cancellationToken);

    Task<AssistanceRequest?> GetByIdAsync(
        Guid requestId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<EvidenceMetadata>>
        GetEvidenceAsync(
            Guid requestId,
            CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<AssistanceRequest> Items, int TotalCount)>
        ListAsync(
            Guid currentUserId,
            bool canReadAll,
            int pageNumber,
            int pageSize,
            AssistanceRequestStatus? status,
            Guid? crisisId,
            string? requestType,
            CancellationToken cancellationToken);

    void AddRequest(AssistanceRequest request);

    void AddStatusHistory(
        AssistanceRequestStatusHistory history);

    void AddEvidence(EvidenceMetadata evidence);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);
}