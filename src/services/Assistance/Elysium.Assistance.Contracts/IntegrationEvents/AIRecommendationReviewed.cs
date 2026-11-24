namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record AIRecommendationReviewed(
    Guid AssistanceRequestId,
    Guid IntelligenceRecommendationId,
    Guid AiReviewId,
    int ReviewSequence,
    string OriginalRecommendationKind,
    int? OriginalRecommendedPriority,
    string HumanDecision,
    bool WasOverridden,
    int? ModifiedPriority,
    Guid? ModifiedCoordinatorUserId,
    string? OverrideReason,
    Guid ReviewedByUserId,
    DateTime ReviewedAtUtc);