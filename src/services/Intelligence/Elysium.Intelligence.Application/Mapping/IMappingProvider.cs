namespace Elysium.Intelligence.Application.Mapping;

public interface IMappingProvider
{
    string ProviderName { get; }

    MappingLookupResult Lookup(decimal? latitude, decimal? longitude);
}
