namespace Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

public sealed record CaptureAiRecommendationRequest(
    Guid IntelligenceRecommendationId,
    string IntelligenceRowVersion,
    string SubjectType,
    string RecommendationKind,
    string ProviderName,
    string ProviderVersion,
    decimal Confidence,
    int? RecommendedPriority,
    decimal? Score,
    string Explanation,
    DateTime GeneratedAtUtc,
    string CorrelationId);