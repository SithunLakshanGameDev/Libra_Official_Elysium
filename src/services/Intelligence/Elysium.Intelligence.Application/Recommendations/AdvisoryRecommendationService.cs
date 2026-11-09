using System.Globalization;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed class AdvisoryRecommendationService
{
    private readonly IAiRecommendationProvider _recommendationProvider;

    public AdvisoryRecommendationService(IAiRecommendationProvider recommendationProvider)
    {
        _recommendationProvider = recommendationProvider;
    }

    public async Task<AdvisoryRecommendation> CreateAsync(
        RecommendationRequest request,
        Guid actorId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (actorId == Guid.Empty)
        {
            throw new ArgumentException("Actor ID is required.", nameof(actorId));
        }

        var recommendation = await _recommendationProvider.RecommendAsync(request, cancellationToken);
        var audit = new AuditRecord(
            actorId,
            "recommendation.recorded",
            recommendation.SubjectType,
            recommendation.SubjectId,
            BuildPayloadSummary(recommendation));

        return new AdvisoryRecommendation(recommendation, audit);
    }

    private static string BuildPayloadSummary(Recommendation recommendation)
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "recommendationId={0};provider={1};version={2};confidence={3:0.0000};status={4};requiresReview={5}",
            recommendation.Id,
            recommendation.ProviderName,
            recommendation.ProviderVersion,
            recommendation.Confidence,
            recommendation.Status,
            recommendation.RequiresHumanReview);
    }
}
