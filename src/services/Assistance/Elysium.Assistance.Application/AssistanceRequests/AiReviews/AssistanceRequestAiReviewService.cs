using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Application.AssistanceRequests.AiReviews;

public sealed class AssistanceRequestAiReviewService
    : IAssistanceRequestAiReviewService
{
    private readonly IAssistanceRequestRepository _repository;
    private readonly IIntegrationEventSerializer _eventSerializer;

    public AssistanceRequestAiReviewService(IAssistanceRequestRepository repository, IIntegrationEventSerializer eventSerializer)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(eventSerializer);

        _repository = repository;
        _eventSerializer = eventSerializer;
    }


    public async Task<AiRecommendationCaptureResult>
        CaptureAsync(
            Guid requestId,
            CaptureAiRecommendationRequest request,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(accessContext);

        var assistanceRequest =
            await _repository.GetByIdAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AiRecommendationCaptureResult.Failed(
                AiRecommendationCaptureFailure.NotFound);
        }

        var existing =
            await _repository.GetAiRecommendationAsync(
                requestId,
                request.IntelligenceRecommendationId,
                cancellationToken);

        if (existing is not null)
        {
            return AiRecommendationCaptureResult.Failed(
                AiRecommendationCaptureFailure.Conflict,
                "The Intelligence recommendation has " +
                "already been captured.");
        }

        byte[] intelligenceRowVersion;

        try
        {
            intelligenceRowVersion =
                Convert.FromBase64String(
                    request.IntelligenceRowVersion);
        }
        catch (FormatException)
        {
            return AiRecommendationCaptureResult.Failed(
                AiRecommendationCaptureFailure.Conflict,
                "The Intelligence row version is invalid.");
        }

        var snapshot =
            new AssistanceRequestAiRecommendation(
                requestId,
                request.IntelligenceRecommendationId,
                intelligenceRowVersion,
                request.SubjectType,
                request.RecommendationKind,
                request.ProviderName,
                request.ProviderVersion,
                request.Confidence,
                request.RecommendedPriority,
                request.Score,
                request.Explanation,
                request.GeneratedAtUtc,
                DateTime.UtcNow,
                request.SourceMessageId,
                request.CorrelationId);

        _repository.AddAiRecommendation(snapshot);

        try
        {
            await _repository.SaveChangesAsync(
                cancellationToken);
        }
        catch (AiRecommendationConflictException)
        {
            return AiRecommendationCaptureResult.Failed(
                AiRecommendationCaptureFailure.Conflict,
                "The Intelligence recommendation has " +
                "already been captured.");
        }

        return AiRecommendationCaptureResult.Success(
            MapRecommendation(snapshot));
    }

    public async Task<
        AssistanceRequestAiReviewOperationResult>
        SubmitReviewAsync(
            Guid requestId,
            SubmitAiReviewRequest request,
            Guid reviewerUserId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(accessContext);

        if (reviewerUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Reviewer user ID is required.",
                nameof(reviewerUserId));
        }

        var assistanceRequest =
            await _repository.GetForUpdateAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure.NotFound);
        }

        var snapshot =
            await _repository.GetAiRecommendationAsync(
                requestId,
                request.IntelligenceRecommendationId,
                cancellationToken);

        if (snapshot is null)
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure.NotFound);
        }

        byte[] suppliedIntelligenceVersion;
        byte[] suppliedRequestVersion;

        try
        {
            suppliedIntelligenceVersion =
                Convert.FromBase64String(
                    request.IntelligenceRowVersion);

            suppliedRequestVersion =
                Convert.FromBase64String(
                    request.AssistanceRequestRowVersion);
        }
        catch (FormatException)
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure.Conflict,
                    "A row version value is invalid.");
        }

        if (!snapshot.IntelligenceRowVersion
                .SequenceEqual(
                    suppliedIntelligenceVersion))
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure.Conflict,
                    "The Intelligence recommendation version " +
                    "does not match the captured snapshot.");
        }

        if (!Enum.TryParse<AiReviewDecision>(
                request.Decision,
                ignoreCase: true,
                out var decision)
            || !Enum.IsDefined(decision))
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure
                        .InvalidOperation,
                    "The AI review decision is invalid.");
        }

        var latestReview =
            await _repository.GetLatestAiReviewAsync(
                snapshot.Id,
                cancellationToken);

        var policy =
            AssistanceRequestAiReviewPolicy.Evaluate(
                decision,
                latestReview?.Decision);

        if (!policy.IsAllowed)
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure.Conflict,
                    policy.Error);
        }

        if (assistanceRequest.Status !=
            AssistanceRequestStatus
                .AwaitingHumanDecision)
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure
                        .InvalidOperation,
                    "The assistance request must be in " +
                    "AwaitingHumanDecision status.");
        }

        var sequence =
            latestReview is null
                ? 1
                : latestReview.ReviewSequence + 1;

        var review = new AssistanceRequestAiReview(
            requestId,
            snapshot.Id,
            snapshot.IntelligenceRecommendationId,
            sequence,
            decision,
            reviewerUserId,
            DateTime.UtcNow,
            request.CorrelationId,
            request.OverrideReason,
            request.ReviewNotes,
            request.ModifiedPriority,
            request.ModifiedCoordinatorUserId);

        AssistanceRequestChangeResult? lifecycleChange =
            decision switch
            {
                AiReviewDecision.Approved =>
                    assistanceRequest.TransitionTo(
                        AssistanceRequestStatus.Approved,
                        reviewerUserId,
                        request.ReviewNotes,
                        DateTime.UtcNow),

                AiReviewDecision.Modified =>
                    assistanceRequest.TransitionTo(
                        AssistanceRequestStatus.Approved,
                        reviewerUserId,
                        request.OverrideReason,
                        DateTime.UtcNow),

                AiReviewDecision.Rejected =>
                    assistanceRequest.TransitionTo(
                        AssistanceRequestStatus.Rejected,
                        reviewerUserId,
                        request.OverrideReason,
                        DateTime.UtcNow),

                AiReviewDecision.Deferred => null,

                _ => null
            };

        if (decision != AiReviewDecision.Deferred)
        {
            if (lifecycleChange is null
                || !lifecycleChange.IsSuccess
                || lifecycleChange.History is null)
            {
                return AssistanceRequestAiReviewOperationResult
                    .Failed(
                        AssistanceRequestAiReviewFailure
                            .InvalidOperation,
                        lifecycleChange?.Error
                        ?? "The request status could not " +
                           "be updated.");
            }

            _repository.AddStatusHistory(
                lifecycleChange.History);
        }

        _repository.SetOriginalRowVersion(
            assistanceRequest,
            suppliedRequestVersion);

        _repository.AddAiReview(review);

        var payload = new AIRecommendationReviewed(
            AssistanceRequestId:
                assistanceRequest.Id,
            IntelligenceRecommendationId:
                snapshot.IntelligenceRecommendationId,
            AiReviewId:
                review.Id,
            ReviewSequence:
                review.ReviewSequence,
            OriginalRecommendationKind:
                snapshot.RecommendationKind,
            OriginalRecommendedPriority:
                snapshot.RecommendedPriority,
            HumanDecision:
                review.Decision.ToString(),
            WasOverridden:
                review.WasOverridden,
            ModifiedPriority:
                review.ModifiedPriority,
            ModifiedCoordinatorUserId:
                review.ModifiedCoordinatorUserId,
            OverrideReason:
                review.OverrideReason,
            ReviewedByUserId:
                review.ReviewerUserId,
            ReviewedAtUtc:
                review.ReviewedAtUtc);

        var envelope =
            new IntegrationEventEnvelope<
                AIRecommendationReviewed>(
                MessageId: Guid.NewGuid(),
                EventType:
                    IntegrationEventNames
                        .AiRecommendationReviewed,
                EventVersion: 1,
                OccurredAtUtc:
                    review.ReviewedAtUtc,
                CorrelationId:
                    review.CorrelationId,
                CausationId:
                    snapshot.SourceMessageId,
                Producer:
                    IntegrationEventProducers
                        .AssistanceService,
                Payload:
                    payload);

        var payloadJson =
            _eventSerializer.Serialize(envelope);

        var outboxMessage = new OutboxMessage(
            eventId: envelope.MessageId,
            eventType: envelope.EventType,
            eventVersion: envelope.EventVersion,
            payloadJson: payloadJson,
            correlationId:
                envelope.CorrelationId.ToString(),
            producer: envelope.Producer,
            occurredAtUtc: envelope.OccurredAtUtc);

        _repository.AddOutboxMessage(outboxMessage);

        if (review.Decision is
    AiReviewDecision.Approved
    or AiReviewDecision.Modified)
        {
            var allocationPayload =
                new ResourceAllocationRequested(
                    AssistanceRequestId:
                        assistanceRequest.Id,
                    AiReviewId:
                        review.Id,
                    IntelligenceRecommendationId:
                        snapshot.IntelligenceRecommendationId,
                    RequestType:
                        assistanceRequest.RequestType,
                    PeopleAffected:
                        assistanceRequest.PeopleAffected,
                    Priority:
                        review.ModifiedPriority
                        ?? snapshot.RecommendedPriority,
                    PreferredCoordinatorUserId:
                        review.ModifiedCoordinatorUserId,
                    RequestedByUserId:
                        review.ReviewerUserId,
                    RequestedAtUtc:
                        review.ReviewedAtUtc);

            var allocationEnvelope =
                new IntegrationEventEnvelope<
                    ResourceAllocationRequested>(
                    MessageId:
                        Guid.NewGuid(),
                    EventType:
                        IntegrationEventNames
                            .ResourceAllocationRequested,
                    EventVersion:
                        1,
                    OccurredAtUtc:
                        review.ReviewedAtUtc,
                    CorrelationId:
                        review.CorrelationId,
                    CausationId:
                        envelope.MessageId,
                    Producer:
                        IntegrationEventProducers
                            .AssistanceService,
                    Payload:
                        allocationPayload);

            var allocationPayloadJson =
                _eventSerializer.Serialize(
                    allocationEnvelope);

            var allocationOutboxMessage =
                new OutboxMessage(
                    eventId:
                        allocationEnvelope.MessageId,
                    eventType:
                        allocationEnvelope.EventType,
                    eventVersion:
                        allocationEnvelope.EventVersion,
                    payloadJson:
                        allocationPayloadJson,
                    correlationId:
                        allocationEnvelope
                            .CorrelationId
                            .ToString(),
                    producer:
                        allocationEnvelope.Producer,
                    occurredAtUtc:
                        allocationEnvelope.OccurredAtUtc);

            _repository.AddOutboxMessage(
                allocationOutboxMessage);
        }

        try
        {
            await _repository.SaveChangesAsync(
                cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return AssistanceRequestAiReviewOperationResult
                .Failed(
                    AssistanceRequestAiReviewFailure
                        .ConcurrencyConflict,
                    "The assistance request has changed. " +
                    "Reload it and retry.");
        }

        return AssistanceRequestAiReviewOperationResult
            .Success(MapReview(review));
    }

    public async Task<AiReviewListResult>
        ListReviewsAsync(
            Guid requestId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accessContext);

        var assistanceRequest =
            await _repository.GetByIdAsync(
                requestId,
                cancellationToken);

        if (assistanceRequest is null
            || !accessContext.CanReadRequest(
                assistanceRequest.RequesterUserId,
                assistanceRequest.CrisisId,
                assistanceRequest.OperationalAreaId))
        {
            return AiReviewListResult.NotFound();
        }

        var reviews =
            await _repository.GetAiReviewsAsync(
                requestId,
                cancellationToken);

        return AiReviewListResult.Success(
            reviews.Select(MapReview).ToArray());
    }

    private static AiRecommendationResponse
        MapRecommendation(
            AssistanceRequestAiRecommendation item)
    {
        return new AiRecommendationResponse(
            item.Id,
            item.AssistanceRequestId,
            item.IntelligenceRecommendationId,
            Convert.ToBase64String(
                item.IntelligenceRowVersion),
            item.SubjectType,
            item.RecommendationKind,
            item.ProviderName,
            item.ProviderVersion,
            item.Confidence,
            item.RecommendedPriority,
            item.Score,
            item.Explanation,
            item.GeneratedAtUtc,
            item.ReceivedAtUtc,
            item.CorrelationId,
            item.SourceMessageId);
    }

    private static AiReviewResponse MapReview(
        AssistanceRequestAiReview item)
    {
        return new AiReviewResponse(
            item.Id,
            item.AssistanceRequestId,
            item.AiRecommendationSnapshotId,
            item.IntelligenceRecommendationId,
            item.ReviewSequence,
            item.Decision.ToString(),
            item.IsFinalDecision,
            item.WasOverridden,
            item.OverrideReason,
            item.ReviewNotes,
            item.ModifiedPriority,
            item.ModifiedCoordinatorUserId,
            item.ReviewerUserId,
            item.ReviewedAtUtc,
            item.CorrelationId,
            Convert.ToBase64String(item.RowVersion));
    }
}