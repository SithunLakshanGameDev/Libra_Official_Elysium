using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Domain.OperationalAreas;
using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Elysium.Assistance.Api.Extensions.EndpointHelpers;

namespace Elysium.Assistance.Api.Endpoints;

public static class IncidentEndpoints
{
    public static IEndpointRouteBuilder MapIncidentEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var incidents = endpoints
            .MapGroup("/api/v1/incidents")
            .WithTags("Incidents")
            .RequireAuthorization(AssistancePolicies.ManageIncidents);

        incidents.MapGet("/", ListIncidentsAsync)
            .WithName("ListIncidents");

        incidents.MapPost("/", CreateIncidentAsync)
            .WithName("CreateIncident");

        incidents.MapGet("/{id:guid}", GetIncidentAsync)
            .WithName("GetIncident");

        incidents.MapPut("/{id:guid}", UpdateIncidentAsync)
            .WithName("UpdateIncident");

        incidents.MapPost("/{id:guid}/status", TransitionIncidentStatusAsync)
            .WithName("TransitionIncidentStatus");

        var areas = incidents
            .MapGroup("/{incidentId:guid}/affected-areas")
            .WithTags("Affected Areas");

        areas.MapGet("/", ListAffectedAreasAsync)
            .WithName("ListAffectedAreas");

        areas.MapPost("/", CreateAffectedAreaAsync)
            .WithName("CreateAffectedArea");

        areas.MapGet("/{areaId:guid}", GetAffectedAreaAsync)
            .WithName("GetAffectedArea");

        areas.MapPut("/{areaId:guid}", UpdateAffectedAreaAsync)
            .WithName("UpdateAffectedArea");

        areas.MapDelete("/{areaId:guid}", DeleteAffectedAreaAsync)
            .WithName("DeleteAffectedArea");

        return endpoints;
    }

    private static async Task<IResult> ListIncidentsAsync(
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var items = await dbContext.Crises
            .AsNoTracking()
            .OrderByDescending(crisis => crisis.UpdatedAtUtc)
            .Select(crisis => ToIncidentResponse(crisis))
            .ToListAsync(cancellationToken);

        return Results.Ok(items);
    }

    private static async Task<IResult> CreateIncidentAsync(
        [FromBody] CreateIncidentRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseCategory(request.Category, out var category)
            || !TryParseSeverity(request.Severity, out var severity))
        {
            return ValidationFailed(
                httpContext,
                new Dictionary<string, string[]>
                {
                    [nameof(request.Category)] = ["Invalid category."],
                    [nameof(request.Severity)] = ["Invalid severity."]
                });
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var userId))
        {
            return Unauthorized(httpContext);
        }

        var crisis = new Crisis(
            request.Name,
            request.Description,
            category,
            severity,
            request.StartedAtUtc,
            userId);

        dbContext.Crises.Add(crisis);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/v1/incidents/{crisis.Id}",
            ToIncidentResponse(crisis));
    }

    private static async Task<IResult> GetIncidentAsync(
        Guid id,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var crisis = await dbContext.Crises
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        return crisis is null
            ? Results.NotFound()
            : Results.Ok(ToIncidentResponse(crisis));
    }

    private static async Task<IResult> UpdateIncidentAsync(
        Guid id,
        [FromBody] UpdateIncidentRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseCategory(request.Category, out var category)
            || !TryParseSeverity(request.Severity, out var severity))
        {
            return ValidationFailed(
                httpContext,
                new Dictionary<string, string[]>
                {
                    [nameof(request.Category)] = ["Invalid category."],
                    [nameof(request.Severity)] = ["Invalid severity."]
                });
        }

        var crisis = await dbContext.Crises
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (crisis is null)
        {
            return Results.NotFound();
        }

        var rowVersionFailure = ApplyRowVersion(
            dbContext,
            crisis,
            request.RowVersion);

        if (rowVersionFailure is not null)
        {
            return rowVersionFailure;
        }

        crisis.UpdateDetails(
            request.Name,
            request.Description,
            category,
            severity,
            request.StartedAtUtc);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrencyProblem(httpContext);
        }

        return Results.Ok(ToIncidentResponse(crisis));
    }

    private static async Task<IResult> TransitionIncidentStatusAsync(
        Guid id,
        [FromBody] TransitionIncidentStatusRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseStatus(request.ToStatus, out var toStatus))
        {
            return ValidationFailed(
                httpContext,
                new Dictionary<string, string[]>
                {
                    [nameof(request.ToStatus)] = ["Invalid status."]
                });
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var userId))
        {
            return Unauthorized(httpContext);
        }

        var crisis = await dbContext.Crises
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (crisis is null)
        {
            return Results.NotFound();
        }

        var rowVersionFailure = ApplyRowVersion(
            dbContext,
            crisis,
            request.RowVersion);

        if (rowVersionFailure is not null)
        {
            return rowVersionFailure;
        }

        CrisisStatusHistory history;
        try
        {
            history = crisis.TransitionStatus(
                toStatus,
                userId,
                request.Reason);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Status transition failed.",
                detail: ex.Message);
        }

        dbContext.CrisisStatusHistory.Add(history);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrencyProblem(httpContext);
        }

        return Results.Ok(ToIncidentResponse(crisis));
    }

    private static async Task<IResult> ListAffectedAreasAsync(
        Guid incidentId,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Crises.AnyAsync(
                crisis => crisis.Id == incidentId,
                cancellationToken))
        {
            return Results.NotFound();
        }

        var items = await dbContext.OperationalAreas
            .AsNoTracking()
            .Where(area => area.CrisisId == incidentId)
            .OrderBy(area => area.Title)
            .Select(area => ToAffectedAreaResponse(area))
            .ToListAsync(cancellationToken);

        return Results.Ok(items);
    }

    private static async Task<IResult> CreateAffectedAreaAsync(
        Guid incidentId,
        [FromBody] UpsertAffectedAreaRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Crises.AnyAsync(
                crisis => crisis.Id == incidentId,
                cancellationToken))
        {
            return Results.NotFound();
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var userId))
        {
            return Unauthorized(httpContext);
        }

        if (!TryParseAreaSeverity(request.Severity, out var severity))
        {
            return ValidationFailed(
                httpContext,
                new Dictionary<string, string[]>
                {
                    [nameof(request.Severity)] = ["Invalid severity."]
                });
        }

        OperationalArea area;
        try
        {
            area = new OperationalArea(
                incidentId,
                request.Title,
                request.Description,
                severity,
                request.Latitude,
                request.Longitude,
                request.RadiusMetres,
                request.IsPublic,
                userId);
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or ArgumentException)
        {
            return GeographyValidationProblem(httpContext, ex);
        }

        dbContext.OperationalAreas.Add(area);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/v1/incidents/{incidentId}/affected-areas/{area.Id}",
            ToAffectedAreaResponse(area));
    }

    private static async Task<IResult> GetAffectedAreaAsync(
        Guid incidentId,
        Guid areaId,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var area = await dbContext.OperationalAreas
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == areaId && item.CrisisId == incidentId,
                cancellationToken);

        return area is null
            ? Results.NotFound()
            : Results.Ok(ToAffectedAreaResponse(area));
    }

    private static async Task<IResult> UpdateAffectedAreaAsync(
        Guid incidentId,
        Guid areaId,
        [FromBody] UpsertAffectedAreaRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseAreaSeverity(request.Severity, out var severity)
            || !TryParseAreaStatus(request.Status, out var status))
        {
            return ValidationFailed(
                httpContext,
                new Dictionary<string, string[]>
                {
                    [nameof(request.Severity)] = ["Invalid severity."],
                    [nameof(request.Status)] = ["Invalid status."]
                });
        }

        var area = await dbContext.OperationalAreas
            .SingleOrDefaultAsync(
                item => item.Id == areaId && item.CrisisId == incidentId,
                cancellationToken);

        if (area is null)
        {
            return Results.NotFound();
        }

        var rowVersionFailure = ApplyRowVersion(
            dbContext,
            area,
            request.RowVersion);

        if (rowVersionFailure is not null)
        {
            return rowVersionFailure;
        }

        try
        {
            area.Update(
                request.Title,
                request.Description,
                severity,
                request.Latitude,
                request.Longitude,
                request.RadiusMetres,
                request.IsPublic,
                status);
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or ArgumentException)
        {
            return GeographyValidationProblem(httpContext, ex);
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrencyProblem(httpContext);
        }

        return Results.Ok(ToAffectedAreaResponse(area));
    }

    private static async Task<IResult> DeleteAffectedAreaAsync(
        Guid incidentId,
        Guid areaId,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var area = await dbContext.OperationalAreas
            .SingleOrDefaultAsync(
                item => item.Id == areaId && item.CrisisId == incidentId,
                cancellationToken);

        if (area is null)
        {
            return Results.NotFound();
        }

        area.Update(
            area.Title,
            area.Description,
            area.Severity,
            area.Latitude,
            area.Longitude,
            area.RadiusMetres,
            area.IsPublic,
            OperationalAreaStatus.Archived);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static IncidentResponse ToIncidentResponse(Crisis crisis)
    {
        return new IncidentResponse(
            crisis.Id,
            crisis.Name,
            crisis.Description,
            crisis.Category.ToString(),
            crisis.Severity.ToString(),
            crisis.Status.ToString(),
            crisis.StartedAtUtc,
            crisis.EndedAtUtc,
            crisis.CreatedAtUtc,
            crisis.UpdatedAtUtc,
            crisis.CreatedByUserId,
            Convert.ToBase64String(crisis.RowVersion));
    }

    private static AffectedAreaResponse ToAffectedAreaResponse(
        OperationalArea area)
    {
        return new AffectedAreaResponse(
            area.Id,
            area.CrisisId,
            area.Title,
            area.Description,
            area.Severity.ToString(),
            area.Status.ToString(),
            area.IsPublic,
            area.Latitude,
            area.Longitude,
            area.RadiusMetres,
            area.CreatedByUserId,
            area.CreatedAtUtc,
            area.UpdatedAtUtc,
            Convert.ToBase64String(area.RowVersion));
    }

    private static IResult? ApplyRowVersion<TEntity>(
        AssistanceDbContext dbContext,
        TEntity entity,
        string? rowVersion)
        where TEntity : class
    {
        if (string.IsNullOrWhiteSpace(rowVersion))
        {
            return null;
        }

        try
        {
            var bytes = Convert.FromBase64String(rowVersion);
            dbContext.Entry(entity)
                .Property("RowVersion")
                .OriginalValue = bytes;
        }
        catch (FormatException)
        {
            return Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    ["rowVersion"] = ["Row version must be a valid base64 value."]
                });
        }

        return null;
    }

    private static IResult ValidationFailed(
        HttpContext httpContext,
        Dictionary<string, string[]> errors)
    {
        return Results.ValidationProblem(
            errors,
            instance: httpContext.Request.Path,
            title: "One or more validation errors occurred.");
    }

    private static IResult GeographyValidationProblem(
        HttpContext httpContext,
        Exception exception)
    {
        var field = exception switch
        {
            ArgumentOutOfRangeException range => range.ParamName ?? "geometry",
            ArgumentException argument => argument.ParamName ?? "geometry",
            _ => "geometry"
        };

        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                [field!] = [exception.Message]
            },
            instance: httpContext.Request.Path,
            title: "One or more validation errors occurred.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    private static IResult ConcurrencyProblem(HttpContext httpContext)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Concurrency conflict.",
            detail: "The record was modified by another user.",
            instance: httpContext.Request.Path);
    }

    private static bool TryParseCategory(
        string? value,
        out CrisisCategory category)
    {
        return Enum.TryParse(value, true, out category);
    }

    private static bool TryParseSeverity(
        string? value,
        out CrisisSeverity severity)
    {
        return Enum.TryParse(value, true, out severity);
    }

    private static bool TryParseStatus(
        string? value,
        out CrisisStatus status)
    {
        return Enum.TryParse(value, true, out status);
    }

    private static bool TryParseAreaSeverity(
        string? value,
        out OperationalAreaSeverity severity)
    {
        return Enum.TryParse(value, true, out severity);
    }

    private static bool TryParseAreaStatus(
        string? value,
        out OperationalAreaStatus status)
    {
        return Enum.TryParse(value, true, out status)
            || (string.IsNullOrWhiteSpace(value)
                && (status = OperationalAreaStatus.Active) == OperationalAreaStatus.Active);
    }
}

public sealed record CreateIncidentRequest(
    string Name,
    string Description,
    string Category,
    string Severity,
    DateTime StartedAtUtc);

public sealed record UpdateIncidentRequest(
    string Name,
    string Description,
    string Category,
    string Severity,
    DateTime StartedAtUtc,
    string? RowVersion);

public sealed record TransitionIncidentStatusRequest(
    string ToStatus,
    string? Reason,
    string? RowVersion);

public sealed record UpsertAffectedAreaRequest(
    string Title,
    string Description,
    string Severity,
    decimal Latitude,
    decimal Longitude,
    int RadiusMetres,
    bool IsPublic,
    string? Status,
    string? RowVersion);

public sealed record IncidentResponse(
    Guid Id,
    string Name,
    string Description,
    string Category,
    string Severity,
    string Status,
    DateTime StartedAtUtc,
    DateTime? EndedAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    Guid CreatedByUserId,
    string RowVersion);

public sealed record AffectedAreaResponse(
    Guid Id,
    Guid IncidentId,
    string Title,
    string Description,
    string Severity,
    string Status,
    bool IsPublic,
    decimal Latitude,
    decimal Longitude,
    int RadiusMetres,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    string RowVersion);