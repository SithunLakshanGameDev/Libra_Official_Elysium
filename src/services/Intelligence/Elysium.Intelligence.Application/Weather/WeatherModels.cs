namespace Elysium.Intelligence.Application.Weather;

public enum RiskLevel
{
    Low = 0,
    Moderate = 1,
    High = 2,
    Critical = 3
}

public enum HazardType
{
    Flood = 0,
    Landslide = 1,
    Wind = 2,
    Heat = 3,
    Storm = 4
}

public sealed record WeatherCurrent(
    double TemperatureC,
    double RelativeHumidityPct,
    double WindSpeedKmh,
    double WindGustsKmh,
    double PrecipitationMm,
    int WeatherCode);

public sealed record WeatherHourlySummary(
    double MaxPrecipitationMm,
    double TotalPrecipitationMm,
    double MaxWindGustsKmh,
    double MaxPrecipitationProbabilityPct,
    double MaxTemperatureC);

public sealed record WeatherPoint(
    double Latitude,
    double Longitude,
    WeatherCurrent Current,
    WeatherHourlySummary Next24Hours);

public sealed record WeatherSnapshot(
    DateTimeOffset FetchedAt,
    double CenterLatitude,
    double CenterLongitude,
    IReadOnlyList<WeatherPoint> Points);

public sealed record RiskArea(
    double Latitude,
    double Longitude,
    double RadiusMeters,
    RiskLevel Level,
    HazardType Hazard,
    string Reason,
    string Advice);

public sealed record WeatherRiskAnalysis(
    DateTimeOffset GeneratedAt,
    string Source,
    WeatherSnapshot Snapshot,
    IReadOnlyList<RiskArea> Areas);
