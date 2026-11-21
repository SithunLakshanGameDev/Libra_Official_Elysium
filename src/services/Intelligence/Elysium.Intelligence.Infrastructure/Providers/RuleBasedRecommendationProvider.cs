using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class RuleBasedRecommendationProvider : IAiRecommendationProvider
{
    public string ProviderName => RuleBasedRecommendationPolicy.ProviderName;

    public Task<Recommendation> RecommendAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);

        var recommendation = RuleBasedRecommendationPolicy.Create(
            request.SubjectId,
            request.SubjectType,
            request.Kind,
            request.Urgency,
            request.PeopleAffected,
            request.CoverageRatio);

        return Task.FromResult(recommendation);
    }
}
