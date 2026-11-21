namespace Elysium.Intelligence.Application.Recommendations;

public interface IExternalAiProvider
{
    string ProviderName { get; }

    Task<ExternalAiResult> GenerateAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken);
}
