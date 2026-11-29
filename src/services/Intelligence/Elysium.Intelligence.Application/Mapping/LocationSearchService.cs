using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;

namespace Elysium.Intelligence.Application.Mapping;

public sealed class LocationSearchService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;

    public LocationSearchService(HttpClient http, IMemoryCache cache)
    {
        _http = http;
        _cache = cache;
    }

    public async Task<IReadOnlyList<LocationSearchResult>> SearchAsync(
        string query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ArgumentException("Search query is required.", nameof(query));
        }

        var normalized = query.Trim();
        if (normalized.Length > 120)
        {
            normalized = normalized[..120];
        }

        var cacheKey = $"nominatim-search:{normalized.ToLowerInvariant()}";
        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<LocationSearchResult>? cached) && cached is not null)
        {
            return cached;
        }

        var uri =
            $"search?q={Uri.EscapeDataString(normalized)}&format=json&limit=8&addressdetails=0";
        var response = await _http.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();

        var raw = await response.Content.ReadFromJsonAsync<NominatimResult[]>(cancellationToken)
            ?? [];

        var results = raw
            .Select(x => new LocationSearchResult(
                x.DisplayName ?? normalized,
                decimal.TryParse(x.Lat, out var lat) ? lat : null,
                decimal.TryParse(x.Lon, out var lon) ? lon : null,
                x.Type,
                x.Importance))
            .Where(x => x.Latitude is not null && x.Longitude is not null)
            .ToList();

        _cache.Set(cacheKey, results, CacheDuration);
        return results;
    }

    private sealed class NominatimResult
    {
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; init; }

        [JsonPropertyName("lat")]
        public string? Lat { get; init; }

        [JsonPropertyName("lon")]
        public string? Lon { get; init; }

        [JsonPropertyName("type")]
        public string? Type { get; init; }

        [JsonPropertyName("importance")]
        public double? Importance { get; init; }
    }
}

public sealed record LocationSearchResult(
    string Label,
    decimal? Latitude,
    decimal? Longitude,
    string? PlaceType,
    double? Importance);