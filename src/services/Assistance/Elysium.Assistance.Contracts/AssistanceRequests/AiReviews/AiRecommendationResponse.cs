namespace Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
public sealed record AiRecommendationResponse(
    Guid Id,
    Guid AssistanceRequestId,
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
    DateTime ReceivedAtUtc,
    Guid CorrelationId,
    Guid SourceMessageId);