namespace Elysium.Intelligence.Application.Weather;

public interface IWeatherProvider
{
    Task<WeatherSnapshot> GetSnapshotAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken);
}
