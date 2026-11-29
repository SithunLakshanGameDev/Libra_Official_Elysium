using Elysium.Assistance.Application.EmergencyOps;
using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Domain.OperationalAreas;
using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Assistance.Api.Endpoints;

public static class PublicEmergencyOpsEndpoints
{
    private const string RateLimitPolicyName = "public-emergency";

    public static IEndpointRouteBuilder MapPublicEmergencyOpsEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/v1/public")
            .WithTags("Public Emergency Ops");

        group.MapGet("/alerts", ListPublicAlertsAsync)
            .WithName("ListPublicAlerts")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicyName)
            .Produces<IReadOnlyCollection<PublicAlertResponse>>(
                StatusCodes.Status200OK);

        group.MapGet("/affected-areas", ListPublicAffectedAreasAsync)
            .WithName("ListPublicAffectedAreas")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicyName)
            .Produces<IReadOnlyCollection<PublicAffectedAreaResponse>>(
                StatusCodes.Status200OK);

        return endpoints;
    }

    private static async Task<IResult> ListPublicAlertsAsync(
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var alerts = await dbContext.Alerts
            .AsNoTracking()
            .Where(alert => alert.Status == AlertStatus.Published)
            .OrderByDescending(alert => alert.PublishedAtUtc)
            .ToListAsync(cancellationToken);

        var visible = alerts
            .Where(alert => PublicEmergencyOpsFilters.IsPubliclyVisible(alert, utcNow))
            .Select(alert => new PublicAlertResponse(
                alert.Id,
                alert.CrisisId,
                alert.Title,
                alert.Body,
                alert.Category.ToString(),
                alert.Severity.ToString(),
                alert.GetAffectedAreaIds(),
                alert.LocationText,
                alert.IssuingAuthority,
                alert.PublishedAtUtc,
                alert.ExpiresAtUtc))
            .ToList();

        return Results.Ok(visible);
    }

    private static async Task<IResult> ListPublicAffectedAreasAsync(
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var areas = await dbContext.OperationalAreas
            .AsNoTracking()
            .Where(area =>
                area.Status == OperationalAreaStatus.Active
                && area.IsPublic)
            .OrderBy(area => area.Title)
            .Select(area => new PublicAffectedAreaResponse(
                area.Id,
                area.CrisisId,
                area.Title,
                area.Description,
                area.Severity.ToString(),
                area.Latitude,
                area.Longitude,
                area.RadiusMetres))
            .ToListAsync(cancellationToken);

        return Results.Ok(areas);
    }
}

public sealed record PublicAlertResponse(
    Guid Id,
    Guid? CrisisId,
    string Title,
    string Body,
    string Category,
    string Severity,
    IReadOnlyCollection<Guid> AffectedAreaIds,
    string? LocationText,
    string? IssuingAuthority,
    DateTime? PublishedAtUtc,
    DateTime? ExpiresAtUtc);

public sealed record PublicAffectedAreaResponse(
    Guid Id,
    Guid IncidentId,
    string Title,
    string Description,
    string Severity,
    decimal Latitude,
    decimal Longitude,
    int RadiusMetres);