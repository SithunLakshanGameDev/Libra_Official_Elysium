using Elysium.Intelligence.Application.Mapping;

namespace Elysium.Intelligence.Infrastructure.Providers;

public sealed class OpenStreetMapMappingProvider : IMappingProvider
{
    public string ProviderName => "openstreetmap";

    public MappingLookupResult Lookup(decimal? latitude, decimal? longitude)
    {
        if (latitude is null || longitude is null)
        {
            return MappingLookupResult.NotLocated(ProviderName, "Coordinates are required.");
        }

        if (latitude.Value is < -90m or > 90m || longitude.Value is < -180m or > 180m)
        {
            return MappingLookupResult.NotLocated(
                ProviderName,
                "Coordinates are outside the WGS84 range.");
        }

        return MappingLookupResult.LocatedAt(
            ProviderName,
            decimal.Round(latitude.Value, 6, MidpointRounding.AwayFromZero),
            decimal.Round(longitude.Value, 6, MidpointRounding.AwayFromZero));
    }
}
