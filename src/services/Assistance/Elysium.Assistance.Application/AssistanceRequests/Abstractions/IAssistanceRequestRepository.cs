using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.IntegrationEvents;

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
            AssistanceRequestAccessContext accessContext,
            int pageNumber,
            int pageSize,
            AssistanceRequestStatus? status,
            Guid? crisisId,
            string? requestType,
            CancellationToken cancellationToken);
    Task<AssistanceRequest?> GetForUpdateAsync(
    Guid requestId,
    CancellationToken cancellationToken);

    Task<IReadOnlyCollection<
    AssistanceRequestStatusHistory>>
    GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken cancellationToken);

    void SetOriginalRowVersion(
        AssistanceRequest request,
        byte[] rowVersion);

    void AddRequest(AssistanceRequest request);

    void AddStatusHistory(
        AssistanceRequestStatusHistory history);

    void AddEvidence(EvidenceMetadata evidence);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);

    Task<bool> HasOpenEscalationAsync(
    Guid requestId,
    CancellationToken cancellationToken);

    Task<AssistanceRequestEscalation?>
        GetEscalationForUpdateAsync(
            Guid requestId,
            Guid escalationId,
            CancellationToken cancellationToken);

    Task<IReadOnlyCollection<
        AssistanceRequestEscalation>>
        GetEscalationsAsync(
            Guid requestId,
            CancellationToken cancellationToken);

    void AddEscalation(
        AssistanceRequestEscalation escalation);

    Task<AssistanceRequestAiRecommendation?>
    GetAiRecommendationAsync(
        Guid requestId,
        Guid intelligenceRecommendationId,
        CancellationToken cancellationToken);

    Task<AssistanceRequestAiReview?>
        GetLatestAiReviewAsync(
            Guid aiRecommendationSnapshotId,
            CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AssistanceRequestAiReview>>
        GetAiReviewsAsync(
            Guid requestId,
            CancellationToken cancellationToken);

    Task<IReadOnlyCollection<OutboxMessage>>
    GetPendingOutboxMessagesAsync(
        int maximumCount,
        CancellationToken cancellationToken);


    void AddAiRecommendation(
        AssistanceRequestAiRecommendation recommendation);

    void AddAiReview(
        AssistanceRequestAiReview review);

    void AddOutboxMessage(
    OutboxMessage outboxMessage);

    void UpdateOutboxMessage(
    OutboxMessage message);

    Task<InboxMessage?> GetInboxMessageAsync(
    Guid messageId,
    string consumerName,
    CancellationToken cancellationToken);

    void AddInboxMessage(
        InboxMessage inboxMessage);

}