using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Elysium.Intelligence.Application.Weather;
using Microsoft.Extensions.Options;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class GeminiOptions
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-2.5-flash";
}

public sealed class GeminiRiskAnalyzer : IRiskAnalyzer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public GeminiRiskAnalyzer(HttpClient httpClient, IOptions<GeminiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public string SourceName => "gemini";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.ApiKey);

    public async Task<IReadOnlyList<RiskArea>> AnalyzeAsync(
        WeatherSnapshot snapshot,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!IsConfigured)
        {
            throw new InvalidOperationException("Gemini API key is not configured.");
        }

        var model = string.IsNullOrWhiteSpace(_options.Model) ? "gemini-2.5-flash" : _options.Model.Trim();
        var path = $"v1beta/models/{model}:generateContent";

        var prompt = BuildPrompt(snapshot);
        var body = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.2,
                responseMimeType = "application/json",
                responseSchema = new
                {
                    type = "ARRAY",
                    items = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            latitude = new { type = "NUMBER" },
                            longitude = new { type = "NUMBER" },
                            radiusMeters = new { type = "NUMBER" },
                            level = new { type = "STRING", @enum = new[] { "low", "moderate", "high", "critical" } },
                            hazard = new { type = "STRING", @enum = new[] { "flood", "landslide", "wind", "heat", "storm" } },
                            reason = new { type = "STRING" },
                            advice = new { type = "STRING" }
                        },
                        required = new[] { "latitude", "longitude", "radiusMeters", "level", "hazard", "reason", "advice" }
                    }
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        request.Headers.TryAddWithoutValidation("x-goog-api-key", _options.ApiKey);
        request.Content = JsonContent.Create(body);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var payload = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Gemini HTTP {(int)response.StatusCode}: {Truncate(payload, 300)}");
        }

        using var document = JsonDocument.Parse(payload);
        var text = ExtractText(document.RootElement);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("Gemini returned an empty response.");
        }

        var parsed = JsonSerializer.Deserialize<List<GeminiRiskDto>>(text, JsonOptions)
            ?? throw new InvalidOperationException("Gemini returned invalid JSON.");

        return parsed
            .Select(Map)
            .Where(a => a is not null)
            .Cast<RiskArea>()
            .OrderByDescending(a => a.Level)
            .ToList();
    }

    private static string BuildPrompt(WeatherSnapshot snapshot)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are a disaster-risk analyst for the Elysium emergency platform.");
        sb.AppendLine("Given the Open-Meteo weather grid below, return ONLY high-risk areas near the user.");
        sb.AppendLine("Only flag an area when the weather data supports it. Prefer fewer, higher-confidence areas.");
        sb.AppendLine("radiusMeters should be between 2000 and 12000.");
        sb.AppendLine($"User location: lat={snapshot.CenterLatitude:F4}, lon={snapshot.CenterLongitude:F4}");
        sb.AppendLine($"FetchedAtUtc: {snapshot.FetchedAt:O}");
        sb.AppendLine("Grid points (current + next 24h summary):");

        foreach (var point in snapshot.Points)
        {
            sb.AppendLine(
                $"- lat={point.Latitude:F4}, lon={point.Longitude:F4}; " +
                $"temp={point.Current.TemperatureC:F1}C humidity={point.Current.RelativeHumidityPct:F0}% " +
                $"wind={point.Current.WindSpeedKmh:F1} gust={point.Current.WindGustsKmh:F1} " +
                $"precipNow={point.Current.PrecipitationMm:F1} code={point.Current.WeatherCode}; " +
                $"rain24={point.Next24Hours.TotalPrecipitationMm:F1}mm maxGust={point.Next24Hours.MaxWindGustsKmh:F1} " +
                $"precipProb={point.Next24Hours.MaxPrecipitationProbabilityPct:F0}% maxTemp={point.Next24Hours.MaxTemperatureC:F1}C");
        }

        return sb.ToString();
    }

    private static string? ExtractText(JsonElement root)
    {
        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            return null;
        }

        var content = candidates[0].GetProperty("content");
        if (!content.TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0)
        {
            return null;
        }

        return parts[0].TryGetProperty("text", out var text) ? text.GetString() : null;
    }

    private static RiskArea? Map(GeminiRiskDto dto)
    {
        if (!Enum.TryParse<RiskLevel>(dto.Level, ignoreCase: true, out var level))
        {
            return null;
        }

        if (!Enum.TryParse<HazardType>(dto.Hazard, ignoreCase: true, out var hazard))
        {
            return null;
        }

        var radius = dto.RadiusMeters is > 0 and <= 50000 ? dto.RadiusMeters : 5000;
        var reason = string.IsNullOrWhiteSpace(dto.Reason) ? "Elevated weather risk." : dto.Reason.Trim();
        var advice = string.IsNullOrWhiteSpace(dto.Advice) ? "Follow official local guidance." : dto.Advice.Trim();

        return new RiskArea(
            dto.Latitude,
            dto.Longitude,
            radius,
            level,
            hazard,
            reason,
            advice);
    }

    private static string Truncate(string value, int max)
        => value.Length <= max ? value : value[..max];

    private sealed class GeminiRiskDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double RadiusMeters { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Hazard { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string Advice { get; set; } = string.Empty;
    }
}
