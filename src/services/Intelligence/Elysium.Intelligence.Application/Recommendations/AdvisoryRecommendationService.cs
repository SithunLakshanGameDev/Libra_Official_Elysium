using System.Globalization;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed class AdvisoryRecommendationService
{
    private readonly IAiRecommendationProvider _recommendationProvider;
    private readonly IRecommendationRepository _recommendations;

    public AdvisoryRecommendationService(
        IAiRecommendationProvider recommendationProvider,
        IRecommendationRepository recommendations)
    {
        _recommendationProvider = recommendationProvider;
        _recommendations = recommendations;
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

        await _recommendations.AddAsync(recommendation, audit, cancellationToken);
        return new AdvisoryRecommendation(recommendation, audit);
    }

    public Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Recommendation ID is required.", nameof(id));
        }

        return _recommendations.GetAsync(id, cancellationToken);
    }

    private static string BuildPayloadSummary(Recommendation recommendation)
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "recommendationId={0};provider={1};version={2};priority={3};score={4};confidence={5:0.0000};status={6};requiresReview={7}",
            recommendation.Id,
            recommendation.ProviderName,
            recommendation.ProviderVersion,
            recommendation.Priority?.ToString() ?? "none",
            recommendation.Score?.ToString("0.0000", CultureInfo.InvariantCulture) ?? "none",
            recommendation.Confidence,
            recommendation.Status,
            recommendation.RequiresHumanReview);
    }
}
