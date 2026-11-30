using System.Globalization;
using System.Text.Json;
using Elysium.Intelligence.Application.Weather;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class OpenMeteoWeatherProvider : IWeatherProvider
{
    /// <summary>~10 km in degrees of latitude.</summary>
    public const double GridStepDegrees = 0.09;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public OpenMeteoWeatherProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherSnapshot> GetSnapshotAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken)
    {
        var points = BuildGrid(latitude, longitude);
        var latParam = string.Join(',', points.Select(p => p.lat.ToString("F4", CultureInfo.InvariantCulture)));
        var lonParam = string.Join(',', points.Select(p => p.lon.ToString("F4", CultureInfo.InvariantCulture)));

        var path =
            $"forecast?latitude={latParam}&longitude={lonParam}" +
            "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,wind_gusts_10m,precipitation,weather_code" +
            "&hourly=temperature_2m,relative_humidity_2m,wind_speed_10m,precipitation,precipitation_probability" +
            "&forecast_hours=24&timezone=auto";

        using var response = await _httpClient.GetAsync(path, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        var root = document.RootElement;
        var locations = root.ValueKind == JsonValueKind.Array
            ? root.EnumerateArray().ToList()
            : [root];

        if (locations.Count != points.Count)
        {
            throw new InvalidOperationException(
                $"Open-Meteo returned {locations.Count} locations for {points.Count} requested points.");
        }

        var weatherPoints = new List<WeatherPoint>(locations.Count);
        for (var i = 0; i < locations.Count; i++)
        {
            weatherPoints.Add(ParseLocation(locations[i], points[i].lat, points[i].lon));
        }

        return new WeatherSnapshot(
            DateTimeOffset.UtcNow,
            latitude,
            longitude,
            weatherPoints);
    }

    internal static List<(double lat, double lon)> BuildGrid(double centerLat, double centerLon)
    {
        var list = new List<(double, double)>(9);
        for (var dLat = -1; dLat <= 1; dLat++)
        {
            for (var dLon = -1; dLon <= 1; dLon++)
            {
                var lat = Math.Clamp(centerLat + (dLat * GridStepDegrees), -90, 90);
                var lon = NormalizeLongitude(centerLon + (dLon * GridStepDegrees));
                list.Add((lat, lon));
            }
        }

        return list;
    }

    private static double NormalizeLongitude(double longitude)
    {
        while (longitude > 180)
        {
            longitude -= 360;
        }

        while (longitude < -180)
        {
            longitude += 360;
        }

        return longitude;
    }

    private static WeatherPoint ParseLocation(JsonElement location, double fallbackLat, double fallbackLon)
    {
        var lat = location.TryGetProperty("latitude", out var latEl)
            ? latEl.GetDouble()
            : fallbackLat;
        var lon = location.TryGetProperty("longitude", out var lonEl)
            ? lonEl.GetDouble()
            : fallbackLon;

        var currentEl = location.GetProperty("current");
        var current = new WeatherCurrent(
            ReadDouble(currentEl, "temperature_2m"),
            ReadDouble(currentEl, "relative_humidity_2m"),
            ReadDouble(currentEl, "wind_speed_10m"),
            ReadDouble(currentEl, "wind_gusts_10m"),
            ReadDouble(currentEl, "precipitation"),
            (int)ReadDouble(currentEl, "weather_code"));

        var hourly = location.GetProperty("hourly");
        var precip = ReadArray(hourly, "precipitation");
        var humidity = ReadArray(hourly, "relative_humidity_2m");
        var wind = ReadArray(hourly, "wind_speed_10m");
        var temp = ReadArray(hourly, "temperature_2m");
        var precipProb = ReadArray(hourly, "precipitation_probability");

        _ = humidity;
        _ = wind;

        var summary = new WeatherHourlySummary(
            MaxPrecipitationMm: precip.Count == 0 ? 0 : precip.Max(),
            TotalPrecipitationMm: precip.Sum(),
            MaxWindGustsKmh: Math.Max(current.WindGustsKmh, wind.Count == 0 ? 0 : wind.Max()),
            MaxPrecipitationProbabilityPct: precipProb.Count == 0 ? 0 : precipProb.Max(),
            MaxTemperatureC: temp.Count == 0 ? current.TemperatureC : temp.Max());

        return new WeatherPoint(lat, lon, current, summary);
    }

    private static double ReadDouble(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return 0;
        }

        return value.GetDouble();
    }

    private static List<double> ReadArray(JsonElement hourly, string name)
    {
        if (!hourly.TryGetProperty(name, out var array) || array.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return array.EnumerateArray()
            .Select(v => v.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined ? 0d : v.GetDouble())
            .ToList();
    }
}
