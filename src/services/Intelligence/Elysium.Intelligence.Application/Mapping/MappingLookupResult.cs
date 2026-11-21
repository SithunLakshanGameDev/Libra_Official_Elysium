namespace Elysium.Intelligence.Application.Mapping;

public sealed record MappingLookupResult(
    bool Located,
    decimal? Latitude,
    decimal? Longitude,
    string ProviderName,
    string? FailureReason)
{
    public static MappingLookupResult LocatedAt(
        string providerName,
        decimal latitude,
        decimal longitude)
    {
        return new MappingLookupResult(true, latitude, longitude, providerName, null);
    }

    public static MappingLookupResult NotLocated(string providerName, string failureReason)
    {
        return new MappingLookupResult(false, null, null, providerName, failureReason);
    }
}
