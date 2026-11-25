using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

internal sealed class FakeAssistanceRequestRepository
    : IAssistanceRequestRepository
{
    public bool CrisisExists { get; set; } = true;

    public bool AreaBelongsToCrisis { get; set; } = true;

    public List<OutboxMessage> OutboxMessages { get; } = [];

    public List<AssistanceRequest> Requests { get; } = [];

    public byte[]? OriginalRowVersion { get; private set; }

    public bool ThrowConcurrencyConflict { get; set; }

    public List<AssistanceRequestEscalation> Escalations { get; } = [];

    public bool ThrowOpenEscalationConflict { get; set; }

    public List<AssistanceRequestStatusHistory> History { get; } = [];

    public List<EvidenceMetadata> Evidence { get; } = [];

    public List<AssistanceRequestAiRecommendation> AiRecommendations { get; } = [];

    public List<AssistanceRequestAiReview> AiReviews { get; } = [];

    public bool ThrowAiRecommendationConflict { get; set;}

    public List<InboxMessage> InboxMessages {get;} = [];

    public Task<bool> HasOpenEscalationAsync(
    Guid requestId,
    CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Escalations.Any(escalation =>
                escalation.AssistanceRequestId ==
                    requestId
                && !escalation.IsResolved));
    }

    public Task<AssistanceRequestEscalation?>
        GetEscalationForUpdateAsync(
            Guid requestId,
            Guid escalationId,
            CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Escalations.SingleOrDefault(escalation =>
                escalation.Id == escalationId
                && escalation.AssistanceRequestId ==
                    requestId));
    }

    public Task<IReadOnlyCollection<
        AssistanceRequestEscalation>>
        GetEscalationsAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        IReadOnlyCollection<
            AssistanceRequestEscalation> items =
            Escalations
                .Where(escalation =>
                    escalation.AssistanceRequestId ==
                        requestId)
                .OrderBy(escalation =>
                    escalation.EscalatedAtUtc)
                .ThenBy(escalation =>
                    escalation.Id)
                .ToArray();

        return Task.FromResult(items);
    }

    public void AddEscalation(
        AssistanceRequestEscalation escalation)
    {
        Escalations.Add(escalation);
    }

    public Task<bool> CrisisExistsAsync(
        Guid crisisId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(CrisisExists);
    }

    public Task<bool>
        OperationalAreaBelongsToCrisisAsync(
            Guid operationalAreaId,
            Guid crisisId,
            CancellationToken cancellationToken)
    {
        return Task.FromResult(AreaBelongsToCrisis);
    }

    public Task<bool> ReferenceNumberExistsAsync(
        string referenceNumber,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Requests.Any(request =>
                request.ReferenceNumber ==
                referenceNumber));
    }

    public Task<AssistanceRequest?> GetByIdAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Requests.SingleOrDefault(request =>
                request.Id == requestId));
    }

    public Task<IReadOnlyCollection<EvidenceMetadata>>
        GetEvidenceAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        IReadOnlyCollection<EvidenceMetadata> evidence =
            Evidence
                .Where(item =>
                    item.AssistanceRequestId ==
                    requestId)
                .ToArray();

        return Task.FromResult(evidence);
    }

    public Task<(
    IReadOnlyCollection<AssistanceRequest> Items,
    int TotalCount)> ListAsync(
        AssistanceRequestAccessContext accessContext,
        int pageNumber,
        int pageSize,
        AssistanceRequestStatus? status,
        Guid? crisisId,
        string? requestType,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accessContext);

        var query = Requests.AsEnumerable();

        if (!accessContext.CanReadAll)
        {
            query = query.Where(request =>
                accessContext.CanReadRequest(
                    request.RequesterUserId,
                    request.CrisisId,
                    request.OperationalAreaId));
        }

        if (status.HasValue)
        {
            query = query.Where(request =>
                request.Status == status.Value);
        }

        if (crisisId.HasValue)
        {
            query = query.Where(request =>
                request.CrisisId == crisisId.Value);
        }

        if (!string.IsNullOrWhiteSpace(requestType))
        {
            var normalizedRequestType =
                requestType.Trim();

            query = query.Where(request =>
                string.Equals(
                    request.RequestType,
                    normalizedRequestType,
                    StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = query.Count();

        IReadOnlyCollection<AssistanceRequest> items =
            query
                .OrderByDescending(request =>
                    request.SubmittedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToArray();

        return Task.FromResult((items, totalCount));
    }

    public void AddRequest(AssistanceRequest request)
    {
        Requests.Add(request);
    }

    public void AddStatusHistory(
        AssistanceRequestStatusHistory history)
    {
        History.Add(history);
    }

    public void AddEvidence(EvidenceMetadata evidence)
    {
        Evidence.Add(evidence);
    }

    public Task<int> SaveChangesAsync(
    CancellationToken cancellationToken)
    {
        if (ThrowConcurrencyConflict)
        {
            throw new ConcurrencyConflictException(
                "Simulated concurrency conflict.");
        }

        if (ThrowOpenEscalationConflict)
        {
            throw new OpenEscalationConflictException(
                "Simulated open escalation conflict.");
        }
        if (ThrowAiRecommendationConflict)
        {
            throw new AiRecommendationConflictException(
                "Simulated AI recommendation conflict.");
        }

        return Task.FromResult(1);
    }

    public Task<AssistanceRequest?> GetForUpdateAsync(
    Guid requestId,
    CancellationToken cancellationToken)
    {
        return Task.FromResult(
            Requests.SingleOrDefault(request =>
                request.Id == requestId));
    }

    public Task<IReadOnlyCollection<
    AssistanceRequestStatusHistory>>
    GetStatusHistoryAsync(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        IReadOnlyCollection<
            AssistanceRequestStatusHistory> items =
            History
                .Where(history =>
                    history.AssistanceRequestId ==
                    requestId)
                .OrderBy(history =>
                    history.ChangedAtUtc)
                .ThenBy(history =>
                    history.Id)
                .ToArray();

        return Task.FromResult(items);
    }

    public void SetOriginalRowVersion(
        AssistanceRequest request,
        byte[] rowVersion)
    {
        OriginalRowVersion = rowVersion.ToArray();
    }

    public Task<AssistanceRequestAiRecommendation?>
    GetAiRecommendationAsync(
        Guid requestId,
        Guid intelligenceRecommendationId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            AiRecommendations.SingleOrDefault(
                recommendation =>
                    recommendation.AssistanceRequestId
                        == requestId
                    && recommendation
                        .IntelligenceRecommendationId
                        == intelligenceRecommendationId));
    }

    public Task<AssistanceRequestAiReview?>
        GetLatestAiReviewAsync(
            Guid aiRecommendationSnapshotId,
            CancellationToken cancellationToken)
    {
        return Task.FromResult(
            AiReviews
                .Where(review =>
                    review.AiRecommendationSnapshotId
                        == aiRecommendationSnapshotId)
                .OrderByDescending(review =>
                    review.ReviewSequence)
                .FirstOrDefault());
    }

    public Task<IReadOnlyCollection<
        AssistanceRequestAiReview>>
        GetAiReviewsAsync(
            Guid requestId,
            CancellationToken cancellationToken)
    {
        IReadOnlyCollection<
            AssistanceRequestAiReview> reviews =
            AiReviews
                .Where(review =>
                    review.AssistanceRequestId
                        == requestId)
                .OrderBy(review =>
                    review.ReviewedAtUtc)
                .ThenBy(review =>
                    review.ReviewSequence)
                .ThenBy(review =>
                    review.Id)
                .ToArray();

        return Task.FromResult(reviews);
    }

    public Task<IReadOnlyCollection<OutboxMessage>>
    GetPendingOutboxMessagesAsync(
        int maximumCount,
        CancellationToken cancellationToken)
    {
        IReadOnlyCollection<OutboxMessage> messages =
            OutboxMessages
                .Where(message =>
                    !message.PublishedAtUtc.HasValue)
                .OrderBy(message =>
                    message.OccurredAtUtc)
                .Take(maximumCount)
                .ToList();

        return Task.FromResult(messages);
    }

    public Task<InboxMessage?> GetInboxMessageAsync(Guid messageId,string consumerName,CancellationToken cancellationToken)
    {
        InboxMessage? inboxMessage =
            InboxMessages.SingleOrDefault(
                item =>
                    item.MessageId == messageId
                    && item.ConsumerName == consumerName);

        return Task.FromResult(
            inboxMessage);
    }

    public void AddAiRecommendation( AssistanceRequestAiRecommendation recommendation)
    { AiRecommendations.Add(recommendation);}

    public void AddAiReview(AssistanceRequestAiReview review)
    { AiReviews.Add(review); }

    public void AddOutboxMessage( OutboxMessage outboxMessage)
    { OutboxMessages.Add(outboxMessage);}

    public void UpdateOutboxMessage(OutboxMessage message)
    {}

    public void AddInboxMessage(InboxMessage inboxMessage)
    { InboxMessages.Add(inboxMessage); }
}