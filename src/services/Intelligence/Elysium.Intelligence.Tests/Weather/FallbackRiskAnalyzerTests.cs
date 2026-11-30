using System.Net;
using System.Text;
using Elysium.Intelligence.Application.Weather;
using Elysium.Intelligence.Infrastructure.Providers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Elysium.Intelligence.Tests.Weather;

public sealed class FallbackRiskAnalyzerTests
{
    [Fact]
    public async Task Falls_back_to_rules_when_gemini_key_missing()
    {
        var gemini = CreateGemini(apiKey: "", handler: new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)));
        var rules = new RuleBasedRiskAnalyzer();
        var sut = new FallbackRiskAnalyzer(gemini, rules, NullLogger<FallbackRiskAnalyzer>.Instance);
        var snapshot = SnapshotWithRain(60);

        var areas = await sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Equal("rules", sut.SourceName);
        Assert.Contains(areas, a => a.Hazard == HazardType.Flood);
    }

    [Fact]
    public async Task Falls_back_to_rules_when_gemini_returns_http_error()
    {
        var gemini = CreateGemini(apiKey: "test-key", handler: new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("boom")
            }));
        var rules = new RuleBasedRiskAnalyzer();
        var sut = new FallbackRiskAnalyzer(gemini, rules, NullLogger<FallbackRiskAnalyzer>.Instance);

        var areas = await sut.AnalyzeAsync(SnapshotWithRain(60), CancellationToken.None);

        Assert.Equal("rules", sut.SourceName);
        Assert.NotEmpty(areas);
    }

    [Fact]
    public async Task Falls_back_to_rules_when_gemini_returns_malformed_json()
    {
        var gemini = CreateGemini(apiKey: "test-key", handler: new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"candidates":[{"content":{"parts":[{"text":"not-json"}]}}]}""",
                    Encoding.UTF8,
                    "application/json")
            }));
        var rules = new RuleBasedRiskAnalyzer();
        var sut = new FallbackRiskAnalyzer(gemini, rules, NullLogger<FallbackRiskAnalyzer>.Instance);

        var areas = await sut.AnalyzeAsync(SnapshotWithRain(110), CancellationToken.None);

        Assert.Equal("rules", sut.SourceName);
        Assert.Contains(areas, a => a.Level == RiskLevel.Critical);
    }

    private static GeminiRiskAnalyzer CreateGemini(string apiKey, HttpMessageHandler handler)
    {
        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
        };
        return new GeminiRiskAnalyzer(client, Options.Create(new GeminiOptions
        {
            ApiKey = apiKey,
            Model = "gemini-2.5-flash"
        }));
    }

    private static WeatherSnapshot SnapshotWithRain(double totalMm)
    {
        var point = new WeatherPoint(
            7.29,
            80.63,
            new WeatherCurrent(28, 80, 10, 15, 1, 61),
            new WeatherHourlySummary(totalMm / 4, totalMm, 15, 80, 30));
        return new WeatherSnapshot(DateTimeOffset.UtcNow, 7.29, 80.63, [point]);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => Task.FromResult(_responder(request));
    }
}
