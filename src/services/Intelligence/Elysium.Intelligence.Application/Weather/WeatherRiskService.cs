using Microsoft.Extensions.Caching.Memory;

namespace Elysium.Intelligence.Application.Weather;

public sealed class WeatherRiskService
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly IWeatherProvider _weatherProvider;
    private readonly IRiskAnalyzer _riskAnalyzer;
    private readonly IMemoryCache _cache;

    public WeatherRiskService(
        IWeatherProvider weatherProvider,
        IRiskAnalyzer riskAnalyzer,
        IMemoryCache cache)
    {
        _weatherProvider = weatherProvider;
        _riskAnalyzer = riskAnalyzer;
        _cache = cache;
    }

    public static string CacheKey(double latitude, double longitude, string suffix)
    {
        var lat = Math.Round(latitude, 2, MidpointRounding.AwayFromZero);
        var lon = Math.Round(longitude, 2, MidpointRounding.AwayFromZero);
        return $"weather:{suffix}:{lat:F2}:{lon:F2}";
    }

    public static void EnsureValidCoordinates(double latitude, double longitude)
    {
        if (latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        }

        if (longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        }
    }

    public async Task<WeatherSnapshot> GetWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        EnsureValidCoordinates(latitude, longitude);

        var key = CacheKey(latitude, longitude, "snapshot");
        if (_cache.TryGetValue(key, out WeatherSnapshot? cached) && cached is not null)
        {
            return cached;
        }

        var snapshot = await _weatherProvider.GetSnapshotAsync(latitude, longitude, cancellationToken);
        _cache.Set(key, snapshot, CacheDuration);
        return snapshot;
    }

    public async Task<WeatherRiskAnalysis> GetRiskAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        EnsureValidCoordinates(latitude, longitude);

        var key = CacheKey(latitude, longitude, "risk");
        if (_cache.TryGetValue(key, out WeatherRiskAnalysis? cached) && cached is not null)
        {
            return cached;
        }

        var snapshot = await GetWeatherAsync(latitude, longitude, cancellationToken);
        var areas = await _riskAnalyzer.AnalyzeAsync(snapshot, cancellationToken);
        var analysis = new WeatherRiskAnalysis(
            DateTimeOffset.UtcNow,
            _riskAnalyzer.SourceName,
            snapshot,
            areas);

        _cache.Set(key, analysis, CacheDuration);
        return analysis;
    }
}
