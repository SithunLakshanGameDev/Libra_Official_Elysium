using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Infrastructure.Providers;

namespace Elysium.Intelligence.Tests.Providers;

public sealed class FallbackAiRecommendationProviderTests
{
    [Fact]
    public async Task RecommendAsync_WhenExternalProviderIsNotConfigured_UsesRuleBasedFallback()
    {
        var provider = new FallbackAiRecommendationProvider(
            new ExternalAiProviderAdapter(),
            new RuleBasedRecommendationProvider());

        var recommendation = await provider.RecommendAsync(Request(), CancellationToken.None);

        Assert.Equal(RuleBasedRecommendationPolicy.ProviderName, recommendation.ProviderName);
        Assert.Equal(RuleBasedRecommendationPolicy.ProviderVersion, recommendation.ProviderVersion);
        Assert.Equal(PriorityLevel.Medium, recommendation.Priority);
        Assert.Equal(0.5000m, recommendation.Score);
        Assert.Equal(RecommendationStatus.AwaitingReview, recommendation.Status);
        Assert.Contains("Confidence 0.9000.", recommendation.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RecommendAsync_WhenExternalProviderSucceeds_KeepsTheExternalRecommendation()
    {
        var external = new ScriptedExternalAiProvider();
        var supplied = new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Priority,
            "external-ai",
            "9",
            0.42m,
            "External model suggested a priority.",
            PriorityLevel.High,
            0.7100m);
        external.EnqueueSuccess(supplied);
        var provider = new FallbackAiRecommendationProvider(external, new RuleBasedRecommendationProvider());

        var recommendation = await provider.RecommendAsync(Request(), CancellationToken.None);

        Assert.Same(supplied, recommendation);
        Assert.Equal(1, external.Calls);
    }

    [Fact]
    public async Task RecommendAsync_WhenExternalProviderFailsThenSucceeds_Retries()
    {
        var external = new ScriptedExternalAiProvider();
        external.EnqueueThrow(new InvalidOperationException("temporary outage"));
        var supplied = new Recommendation(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Allocation,
            "external-ai",
            "9",
            0.61m,
            "External model suggested an allocation.");
        external.EnqueueSuccess(supplied);
        var provider = new FallbackAiRecommendationProvider(external, new RuleBasedRecommendationProvider());

        var recommendation = await provider.RecommendAsync(Request(), CancellationToken.None);

        Assert.Same(supplied, recommendation);
        Assert.Equal(2, external.Calls);
    }

    [Fact]
    public async Task RecommendAsync_WhenExternalProviderKeepsFailing_FallsBackAfterRetry()
    {
        var external = new ScriptedExternalAiProvider();
        external.EnqueueFailure("unavailable");
        external.EnqueueThrow(new TimeoutException("timed out"));
        var provider = new FallbackAiRecommendationProvider(external, new RuleBasedRecommendationProvider());

        var recommendation = await provider.RecommendAsync(Request(), CancellationToken.None);

        Assert.Equal("rule-based", recommendation.ProviderName);
        Assert.Equal(2, external.Calls);
    }

    private static RecommendationRequest Request()
    {
        return new RecommendationRequest(
            Guid.NewGuid(),
            "AssistanceRequest",
            RecommendationKind.Priority,
            Urgency: 50,
            PeopleAffected: 250,
            CoverageRatio: 0.5m);
    }

    private sealed class ScriptedExternalAiProvider : IExternalAiProvider
    {
        private readonly Queue<Func<ExternalAiResult>> _results = new();

        public int Calls { get; private set; }

        public string ProviderName => "external-ai";

        public void EnqueueSuccess(Recommendation recommendation)
        {
            _results.Enqueue(() => ExternalAiResult.Success(recommendation));
        }

        public void EnqueueFailure(string reason)
        {
            _results.Enqueue(() => ExternalAiResult.Failed(reason));
        }

        public void EnqueueThrow(Exception exception)
        {
            _results.Enqueue(() => throw exception);
        }

        public Task<ExternalAiResult> GenerateAsync(
            RecommendationRequest request,
            CancellationToken cancellationToken)
        {
            Calls++;
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_results.Dequeue()());
        }
    }
}
