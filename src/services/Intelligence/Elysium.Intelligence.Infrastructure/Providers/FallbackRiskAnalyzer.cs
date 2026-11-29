using Elysium.Intelligence.Application.Weather;
using Microsoft.Extensions.Logging;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class FallbackRiskAnalyzer : IRiskAnalyzer
{
    private readonly GeminiRiskAnalyzer _gemini;
    private readonly RuleBasedRiskAnalyzer _rules;
    private readonly ILogger<FallbackRiskAnalyzer> _logger;
    private string _lastSource = "rules";

    public FallbackRiskAnalyzer(
        GeminiRiskAnalyzer gemini,
        RuleBasedRiskAnalyzer rules,
        ILogger<FallbackRiskAnalyzer> logger)
    {
        _gemini = gemini;
        _rules = rules;
        _logger = logger;
    }

    public string SourceName => _lastSource;

    public async Task<IReadOnlyList<RiskArea>> AnalyzeAsync(
        WeatherSnapshot snapshot,
        CancellationToken cancellationToken)
    {
        if (_gemini.IsConfigured)
        {
            try
            {
                var areas = await _gemini.AnalyzeAsync(snapshot, cancellationToken);
                _lastSource = "gemini";
                return areas;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Gemini risk analysis failed; falling back to rules.");
            }
        }

        _lastSource = "rules";
        return await _rules.AnalyzeAsync(snapshot, cancellationToken);
    }
}
