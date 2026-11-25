namespace Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

public sealed record CaptureAiRecommendationRequest(
    Guid IntelligenceRecommendationId,
    string IntelligenceRowVersion,
    Guid SourceMessageId,
    string SubjectType,
    string RecommendationKind,
    string ProviderName,
    string ProviderVersion,
    decimal Confidence,
    int? RecommendedPriority,
    decimal? Score,
    string Explanation,
    DateTime GeneratedAtUtc,
    Guid CorrelationId);