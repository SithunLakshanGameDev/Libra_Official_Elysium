using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Api.Recommendations;

public sealed record CreateRecommendationRequest(
    Guid SubjectId,
    string? SubjectType,
    RecommendationKind Kind,
    int? Urgency,
    int? PeopleAffected,
    decimal? CoverageRatio,
    Guid ActorId);

public sealed record RecommendationResponse(
    Guid Id,
    Guid SubjectId,
    string SubjectType,
    RecommendationKind Kind,
    PriorityLevel? Priority,
    decimal? Score,
    decimal Confidence,
    string Explanation,
    string ProviderName,
    string ProviderVersion,
    RecommendationStatus Status,
    bool RequiresHumanReview,
    DateTime CreatedAtUtc)
{
    public static RecommendationResponse From(Recommendation recommendation)
    {
        return new RecommendationResponse(
            recommendation.Id,
            recommendation.SubjectId,
            recommendation.SubjectType,
            recommendation.Kind,
            recommendation.Priority,
            recommendation.Score,
            recommendation.Confidence,
            recommendation.Explanation,
            recommendation.ProviderName,
            recommendation.ProviderVersion,
            recommendation.Status,
            recommendation.RequiresHumanReview,
            AsUtc(recommendation.CreatedAtUtc));
    }

    private static DateTime AsUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
