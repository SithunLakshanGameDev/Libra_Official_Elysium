using Elysium.Intelligence.Application.Weather;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class RuleBasedRiskAnalyzer : IRiskAnalyzer
{
    public const double FloodHighMm = 50;
    public const double FloodCriticalMm = 100;
    public const double WindHighKmh = 60;
    public const double HeatC = 38;
    public const double DefaultRadiusMeters = 5000;

    public string SourceName => "rules";

    public Task<IReadOnlyList<RiskArea>> AnalyzeAsync(
        WeatherSnapshot snapshot,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(snapshot);

        var areas = new List<RiskArea>();

        foreach (var point in snapshot.Points)
        {
            var rain24 = point.Next24Hours.TotalPrecipitationMm;
            var gust = Math.Max(point.Current.WindGustsKmh, point.Next24Hours.MaxWindGustsKmh);
            var temp = Math.Max(point.Current.TemperatureC, point.Next24Hours.MaxTemperatureC);

            if (rain24 >= FloodCriticalMm)
            {
                areas.Add(new RiskArea(
                    point.Latitude,
                    point.Longitude,
                    DefaultRadiusMeters,
                    RiskLevel.Critical,
                    HazardType.Flood,
                    $"Forecast rainfall of {rain24:F0} mm in 24 hours.",
                    "Avoid low-lying roads and move to higher ground if flooding begins."));
            }
            else if (rain24 >= FloodHighMm)
            {
                areas.Add(new RiskArea(
                    point.Latitude,
                    point.Longitude,
                    DefaultRadiusMeters,
                    RiskLevel.High,
                    HazardType.Flood,
                    $"Forecast rainfall of {rain24:F0} mm in 24 hours.",
                    "Prepare for surface flooding and monitor local alerts."));
            }

            if (gust >= WindHighKmh)
            {
                areas.Add(new RiskArea(
                    point.Latitude,
                    point.Longitude,
                    DefaultRadiusMeters,
                    RiskLevel.High,
                    HazardType.Wind,
                    $"Wind gusts up to {gust:F0} km/h.",
                    "Secure loose outdoor items and avoid exposed ridges."));
            }

            if (temp >= HeatC)
            {
                areas.Add(new RiskArea(
                    point.Latitude,
                    point.Longitude,
                    DefaultRadiusMeters,
                    RiskLevel.High,
                    HazardType.Heat,
                    $"Temperature reaching {temp:F0} °C.",
                    "Limit outdoor activity and stay hydrated."));
            }
        }

        IReadOnlyList<RiskArea> result = areas
            .OrderByDescending(a => a.Level)
            .ThenBy(a => a.Hazard.ToString())
            .ToList();

        return Task.FromResult(result);
    }
}
