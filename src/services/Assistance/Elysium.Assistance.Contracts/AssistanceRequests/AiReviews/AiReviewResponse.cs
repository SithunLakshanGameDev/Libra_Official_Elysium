namespace Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

public sealed record AiReviewResponse(
    Guid Id,
    Guid AssistanceRequestId,
    Guid AiRecommendationSnapshotId,
    Guid IntelligenceRecommendationId,
    int ReviewSequence,
    string Decision,
    bool IsFinalDecision,
    bool WasOverridden,
    string? OverrideReason,
    string? ReviewNotes,
    int? ModifiedPriority,
    Guid? ModifiedCoordinatorUserId,
    Guid ReviewerUserId,
    DateTime ReviewedAtUtc,
    string CorrelationId,
    string RowVersion);