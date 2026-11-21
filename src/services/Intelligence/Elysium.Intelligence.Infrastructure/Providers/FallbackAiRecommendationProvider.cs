using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class FallbackAiRecommendationProvider : IAiRecommendationProvider
{
    public const int MaxExternalAttempts = 2;

    private readonly IExternalAiProvider _externalAiProvider;
    private readonly RuleBasedRecommendationProvider _ruleBasedProvider;

    public FallbackAiRecommendationProvider(
        IExternalAiProvider externalAiProvider,
        RuleBasedRecommendationProvider ruleBasedProvider)
    {
        _externalAiProvider = externalAiProvider;
        _ruleBasedProvider = ruleBasedProvider;
    }

    public string ProviderName => _ruleBasedProvider.ProviderName;

    public async Task<Recommendation> RecommendAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);

        for (var attempt = 0; attempt < MaxExternalAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var external = await _externalAiProvider.GenerateAsync(request, cancellationToken);
                if (external.Succeeded && external.Recommendation is not null)
                {
                    return external.Recommendation;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception)
            {
                // The external adapter can fail closed. The next attempt, then the
                // deterministic provider, keeps recommendations available offline.
            }
        }

        return await _ruleBasedProvider.RecommendAsync(request, cancellationToken);
    }
}
