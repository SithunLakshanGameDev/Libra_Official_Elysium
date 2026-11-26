namespace Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

public sealed record SubmitAiReviewRequest(
    Guid IntelligenceRecommendationId,
    string IntelligenceRowVersion,
    string AssistanceRequestRowVersion,
    string Decision,
    string? OverrideReason,
    string? ReviewNotes,
    int? ModifiedPriority,
    Guid? ModifiedCoordinatorUserId,
    string CorrelationId);