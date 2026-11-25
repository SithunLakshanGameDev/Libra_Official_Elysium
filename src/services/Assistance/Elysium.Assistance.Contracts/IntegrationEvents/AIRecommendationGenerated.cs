namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record AIRecommendationGenerated(
    Guid RecommendationId,
    string RecommendationRowVersion,
    string SubjectType,
    Guid SubjectId,
    string RecommendationKind,
    string ProviderName,
    string ProviderVersion,
    decimal Confidence,
    int? RecommendedPriority,
    decimal? Score,
    string Explanation,
    DateTime GeneratedAtUtc);