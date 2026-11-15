namespace Elysium.Intelligence.Application.Mapping;

public sealed class MappingUnavailableException : Exception
{
    public MappingUnavailableException(string message)
        : base(message)
    {
    }
}

public sealed record MappingDecision(
    bool Located,
    decimal? Latitude,
    decimal? Longitude,
    string Source,
    string? Message);

public sealed class FallbackMappingService
{
    private readonly IMappingProvider _provider;
    private readonly TimeSpan _timeout;
    private readonly TimeSpan _cacheFor;
    private readonly Dictionary<string, (MappingLookupResult Result, DateTime ExpiresUtc)> _cache = new(StringComparer.Ordinal);
    private readonly object _cacheGate = new();

    public FallbackMappingService(IMappingProvider provider, TimeSpan? timeout = null, TimeSpan? cacheFor = null)
    {
        _provider = provider;
        _timeout = timeout ?? TimeSpan.FromSeconds(2);
        _cacheFor = cacheFor ?? TimeSpan.FromMinutes(5);
    }

    public async Task<MappingDecision> LookupAsync(
        decimal? latitude,
        decimal? longitude,
        decimal? storedLatitude,
        decimal? storedLongitude,
        CancellationToken cancellationToken)
    {
        if (!TryNormalize(latitude, longitude, out var lat, out var lon))
        {
            throw new ArgumentOutOfRangeException(
                nameof(latitude),
                "Coordinates are outside the WGS84 range.");
        }

        var cacheKey = $"{lat:0.000000}:{lon:0.000000}";
        if (TryGetCached(cacheKey, out var cached))
        {
            return FromProvider(cached);
        }

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(_timeout);
            var result = await _provider.LookupAsync(lat, lon, timeout.Token);
            if (result.Located && result.Latitude is decimal locatedLat && result.Longitude is decimal locatedLon)
            {
                Remember(cacheKey, result);
                return FromProvider(MappingLookupResult.LocatedAt(_provider.ProviderName, locatedLat, locatedLon));
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StoredOrUnavailable(storedLatitude, storedLongitude);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return StoredOrUnavailable(storedLatitude, storedLongitude);
        }

        return StoredOrUnavailable(storedLatitude, storedLongitude);
    }

    private MappingDecision StoredOrUnavailable(decimal? storedLatitude, decimal? storedLongitude)
    {
        if (TryNormalize(storedLatitude, storedLongitude, out var lat, out var lon))
        {
            return new MappingDecision(
                true,
                lat,
                lon,
                "stored",
                "Mapping provider is unavailable. Stored coordinates were returned.");
        }

        throw new MappingUnavailableException(
            "The mapping provider did not respond and no stored coordinates were available.");
    }

    private static MappingDecision FromProvider(MappingLookupResult result)
    {
        return new MappingDecision(true, result.Latitude, result.Longitude, "provider", null);
    }

    private bool TryGetCached(string key, out MappingLookupResult result)
    {
        lock (_cacheGate)
        {
            if (_cache.TryGetValue(key, out var entry) && entry.ExpiresUtc > DateTime.UtcNow)
            {
                result = entry.Result;
                return true;
            }

            _cache.Remove(key);
        }

        result = null!;
        return false;
    }

    private void Remember(string key, MappingLookupResult result)
    {
        lock (_cacheGate)
        {
            _cache[key] = (result, DateTime.UtcNow.Add(_cacheFor));
        }
    }

    public static bool TryNormalize(
        decimal? latitude,
        decimal? longitude,
        out decimal latitudeValue,
        out decimal longitudeValue)
    {
        latitudeValue = 0;
        longitudeValue = 0;
        if (latitude is null || longitude is null)
        {
            return false;
        }

        if (latitude.Value is < -90m or > 90m || longitude.Value is < -180m or > 180m)
        {
            return false;
        }

        latitudeValue = decimal.Round(latitude.Value, 6, MidpointRounding.AwayFromZero);
        longitudeValue = decimal.Round(longitude.Value, 6, MidpointRounding.AwayFromZero);
        return true;
    }
}
