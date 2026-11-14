namespace Elysium.Intelligence.Application.Mapping;

public interface IMappingProvider
{
    string ProviderName { get; }

    MappingLookupResult Lookup(decimal? latitude, decimal? longitude);

    Task<MappingLookupResult> LookupAsync(
        decimal? latitude,
        decimal? longitude,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(Lookup(latitude, longitude));
    }
}
