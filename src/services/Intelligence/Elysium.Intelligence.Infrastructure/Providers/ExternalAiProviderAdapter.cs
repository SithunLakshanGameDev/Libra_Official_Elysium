using Elysium.Intelligence.Application.Recommendations;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class ExternalAiProviderAdapter : IExternalAiProvider
{
    public string ProviderName => "external-ai";

    public Task<ExternalAiResult> GenerateAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);

        return Task.FromResult(ExternalAiResult.Failed(
            "External AI provider is not configured."));
    }
}
