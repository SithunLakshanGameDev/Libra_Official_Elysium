using Elysium.Intelligence.Application.Weather;
using Elysium.Intelligence.Infrastructure.Providers;

namespace Elysium.Intelligence.Tests.Weather;

public sealed class RuleBasedRiskAnalyzerTests
{
    private readonly RuleBasedRiskAnalyzer _sut = new();

    [Fact]
    public async Task Analyze_flags_critical_flood_over_100mm()
    {
        var snapshot = SnapshotWithRain(120);

        var areas = await _sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Contains(areas, a => a.Hazard == HazardType.Flood && a.Level == RiskLevel.Critical);
    }

    [Fact]
    public async Task Analyze_flags_high_flood_over_50mm()
    {
        var snapshot = SnapshotWithRain(55);

        var areas = await _sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Contains(areas, a => a.Hazard == HazardType.Flood && a.Level == RiskLevel.High);
        Assert.DoesNotContain(areas, a => a.Level == RiskLevel.Critical);
    }

    [Fact]
    public async Task Analyze_flags_high_wind_over_60kmh()
    {
        var snapshot = SnapshotWithGust(72);

        var areas = await _sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Contains(areas, a => a.Hazard == HazardType.Wind && a.Level == RiskLevel.High);
    }

    [Fact]
    public async Task Analyze_flags_heat_over_38c()
    {
        var point = new WeatherPoint(
            7.29,
            80.63,
            new WeatherCurrent(39, 40, 5, 8, 0, 0),
            new WeatherHourlySummary(0, 0, 8, 0, 39));
        var snapshot = new WeatherSnapshot(DateTimeOffset.UtcNow, 7.29, 80.63, [point]);

        var areas = await _sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Contains(areas, a => a.Hazard == HazardType.Heat && a.Level == RiskLevel.High);
    }

    [Fact]
    public async Task Analyze_returns_empty_when_conditions_are_mild()
    {
        var snapshot = SnapshotWithRain(5);

        var areas = await _sut.AnalyzeAsync(snapshot, CancellationToken.None);

        Assert.Empty(areas);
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

    private static WeatherSnapshot SnapshotWithGust(double gustKmh)
    {
        var point = new WeatherPoint(
            7.29,
            80.63,
            new WeatherCurrent(28, 60, 40, gustKmh, 0, 0),
            new WeatherHourlySummary(0, 0, gustKmh, 10, 29));
        return new WeatherSnapshot(DateTimeOffset.UtcNow, 7.29, 80.63, [point]);
    }
}
