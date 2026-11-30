using System.Security.Claims;
using Elysium.Intelligence.Application.Mapping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace Elysium.Intelligence.Api;

public static class LocationSearchEndpoints
{
    public static IEndpointRouteBuilder MapLocationSearchEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/locations/search", Search)
            .WithName("SearchLocations")
            .WithTags("Mapping")
            .RequireAuthorization()
            .RequireRateLimiting("location-search");

        return app;
    }

    private static async Task<IResult> Search(
        string? q,
        LocationSearchService search,
        ClaimsPrincipal user,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!NotificationEndpoints.IsStaffRole(GetPrimaryRole(user)))
        {
            return ApiProblems.Forbidden(http, "A staff role is required.");
        }

        if (string.IsNullOrWhiteSpace(q))
        {
            return ApiProblems.Validation(http, "q", "Query parameter q is required.");
        }

        try
        {
            var results = await search.SearchAsync(q, cancellationToken);
            return Results.Ok(results);
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
        catch (HttpRequestException)
        {
            return ApiProblems.Unavailable(http, "The location search provider did not respond.");
        }
    }

    private static string GetPrimaryRole(ClaimsPrincipal user)
    {
        return user.FindAll("role").Select(c => c.Value).FirstOrDefault() ?? string.Empty;
    }
}