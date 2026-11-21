using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public interface IAiRecommendationProvider
{
    string ProviderName { get; }

    Task<Recommendation> RecommendAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken);
}
