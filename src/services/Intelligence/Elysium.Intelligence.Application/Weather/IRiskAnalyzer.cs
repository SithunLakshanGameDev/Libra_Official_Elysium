namespace Elysium.Intelligence.Application.Weather;

public interface IRiskAnalyzer
{
    string SourceName { get; }

    Task<IReadOnlyList<RiskArea>> AnalyzeAsync(
        WeatherSnapshot snapshot,
        CancellationToken cancellationToken);
}
