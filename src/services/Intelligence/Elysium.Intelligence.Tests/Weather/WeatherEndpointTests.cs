using System.Net;
using System.Net.Http.Json;
using Elysium.Intelligence.Application.Weather;
using Elysium.Intelligence.Tests.Api;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Elysium.Intelligence.Tests.Weather;

public sealed class WeatherEndpointTests : IClassFixture<IntelligenceApiFactory>
{
    private readonly IntelligenceApiFactory _factory;

    public WeatherEndpointTests(IntelligenceApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_weather_rejects_out_of_range_latitude()
    {
        var client = CreateClientWithFakeWeather();

        var response = await client.GetAsync("/api/v1/public/weather?lat=120&lon=80");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_risk_rejects_out_of_range_longitude()
    {
        var client = CreateClientWithFakeWeather();

        var response = await client.PostAsJsonAsync(
            "/api/v1/public/weather/risk",
            new { latitude = 7.29, longitude = 200 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_weather_returns_snapshot_for_valid_coordinates()
    {
        var client = CreateClientWithFakeWeather();

        var response = await client.GetAsync("/api/v1/public/weather?lat=7.29&lon=80.63");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<WeatherSnapshotDto>();
        Assert.NotNull(body);
        Assert.Equal(7.29, body.CenterLatitude);
        Assert.NotEmpty(body.Points);
    }

    [Fact]
    public async Task Post_risk_returns_rules_source_without_gemini_key()
    {
        var client = CreateClientWithFakeWeather();

        var response = await client.PostAsJsonAsync(
            "/api/v1/public/weather/risk",
            new { latitude = 7.29, longitude = 80.63 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<WeatherRiskDto>();
        Assert.NotNull(body);
        Assert.Equal("rules", body.Source);
        Assert.NotEmpty(body.Areas);
    }

    private HttpClient CreateClientWithFakeWeather()
    {
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IWeatherProvider>();
                services.AddSingleton<IWeatherProvider, FakeWeatherProvider>();
            });
        }).CreateClient();
    }

    private sealed class FakeWeatherProvider : IWeatherProvider
    {
        public Task<WeatherSnapshot> GetSnapshotAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken)
        {
            var point = new WeatherPoint(
                latitude,
                longitude,
                new WeatherCurrent(29, 85, 12, 20, 2, 61),
                new WeatherHourlySummary(20, 60, 25, 90, 31));
            return Task.FromResult(new WeatherSnapshot(
                DateTimeOffset.UtcNow,
                latitude,
                longitude,
                [point]));
        }
    }

    private sealed record WeatherSnapshotDto(
        DateTimeOffset FetchedAt,
        double CenterLatitude,
        double CenterLongitude,
        List<WeatherPointDto> Points);

    private sealed record WeatherPointDto(
        double Latitude,
        double Longitude);

    private sealed record WeatherRiskDto(
        DateTimeOffset GeneratedAt,
        string Source,
        WeatherSnapshotDto Snapshot,
        List<object> Areas);
}
