using Elysium.Intelligence.Application.Weather;

namespace Elysium.Intelligence.Api.Weather;

public static class WeatherEndpoints
{
    public static IEndpointRouteBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/public/weather", GetWeather)
            .WithName("GetPublicWeather")
            .WithTags("Weather")
            .AllowAnonymous();

        app.MapPost("/api/v1/public/weather/risk", GetWeatherRisk)
            .WithName("GetPublicWeatherRisk")
            .WithTags("Weather")
            .AllowAnonymous();

        return app;
    }

    private static async Task<IResult> GetWeather(
        double? lat,
        double? lon,
        WeatherRiskService weather,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (lat is null || lon is null)
        {
            return ApiProblems.Validation(http, "lat", "Query parameters lat and lon are required.");
        }

        try
        {
            var snapshot = await weather.GetWeatherAsync(lat.Value, lon.Value, cancellationToken);
            return Results.Ok(ToSnapshotResponse(snapshot));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ApiProblems.Validation(http, ex.ParamName ?? "lat", ex.Message);
        }
        catch (HttpRequestException)
        {
            return Results.Problem(
                title: "Weather provider unavailable.",
                detail: "Open-Meteo could not be reached. Try again shortly.",
                statusCode: StatusCodes.Status502BadGateway,
                instance: http.Request.Path.Value);
        }
    }

    private static async Task<IResult> GetWeatherRisk(
        WeatherRiskRequest? request,
        WeatherRiskService weather,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return ApiProblems.Validation(http, "request", "Request body is required.");
        }

        try
        {
            var analysis = await weather.GetRiskAsync(request.Latitude, request.Longitude, cancellationToken);
            return Results.Ok(new WeatherRiskResponse(
                analysis.GeneratedAt,
                analysis.Source,
                ToSnapshotResponse(analysis.Snapshot),
                analysis.Areas.Select(ToAreaResponse).ToList()));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return ApiProblems.Validation(http, ex.ParamName ?? "latitude", ex.Message);
        }
        catch (HttpRequestException)
        {
            return Results.Problem(
                title: "Weather provider unavailable.",
                detail: "Open-Meteo could not be reached. Try again shortly.",
                statusCode: StatusCodes.Status502BadGateway,
                instance: http.Request.Path.Value);
        }
    }

    private static WeatherSnapshotResponse ToSnapshotResponse(WeatherSnapshot snapshot)
        => new(
            snapshot.FetchedAt,
            snapshot.CenterLatitude,
            snapshot.CenterLongitude,
            snapshot.Points.Select(p => new WeatherPointResponse(
                p.Latitude,
                p.Longitude,
                new WeatherCurrentResponse(
                    p.Current.TemperatureC,
                    p.Current.RelativeHumidityPct,
                    p.Current.WindSpeedKmh,
                    p.Current.WindGustsKmh,
                    p.Current.PrecipitationMm,
                    p.Current.WeatherCode),
                new WeatherHourlySummaryResponse(
                    p.Next24Hours.MaxPrecipitationMm,
                    p.Next24Hours.TotalPrecipitationMm,
                    p.Next24Hours.MaxWindGustsKmh,
                    p.Next24Hours.MaxPrecipitationProbabilityPct,
                    p.Next24Hours.MaxTemperatureC))).ToList());

    private static RiskAreaResponse ToAreaResponse(RiskArea area)
        => new(
            area.Latitude,
            area.Longitude,
            area.RadiusMeters,
            area.Level.ToString().ToLowerInvariant(),
            area.Hazard.ToString().ToLowerInvariant(),
            area.Reason,
            area.Advice);
}

public sealed record WeatherRiskRequest(double Latitude, double Longitude);

public sealed record WeatherCurrentResponse(
    double TemperatureC,
    double RelativeHumidityPct,
    double WindSpeedKmh,
    double WindGustsKmh,
    double PrecipitationMm,
    int WeatherCode);

public sealed record WeatherHourlySummaryResponse(
    double MaxPrecipitationMm,
    double TotalPrecipitationMm,
    double MaxWindGustsKmh,
    double MaxPrecipitationProbabilityPct,
    double MaxTemperatureC);

public sealed record WeatherPointResponse(
    double Latitude,
    double Longitude,
    WeatherCurrentResponse Current,
    WeatherHourlySummaryResponse Next24Hours);

public sealed record WeatherSnapshotResponse(
    DateTimeOffset FetchedAt,
    double CenterLatitude,
    double CenterLongitude,
    IReadOnlyList<WeatherPointResponse> Points);

public sealed record RiskAreaResponse(
    double Latitude,
    double Longitude,
    double RadiusMeters,
    string Level,
    string Hazard,
    string Reason,
    string Advice);

public sealed record WeatherRiskResponse(
    DateTimeOffset GeneratedAt,
    string Source,
    WeatherSnapshotResponse Snapshot,
    IReadOnlyList<RiskAreaResponse> Areas);
