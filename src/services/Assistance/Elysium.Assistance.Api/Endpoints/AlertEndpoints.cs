using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Contracts.IntegrationEvents;
using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Elysium.Assistance.Api.Extensions.EndpointHelpers;

namespace Elysium.Assistance.Api.Endpoints;

public static class AlertEndpoints
{
    public static IEndpointRouteBuilder MapAlertEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/v1/alerts")
            .WithTags("Alerts")
            .RequireAuthorization(AssistancePolicies.ManageIncidents);

        group.MapGet("/", ListAlertsAsync)
            .WithName("ListAlerts");

        group.MapPost("/", CreateAlertAsync)
            .WithName("CreateAlert");

        group.MapGet("/{id:guid}", GetAlertAsync)
            .WithName("GetAlert");

        group.MapPut("/{id:guid}", UpdateAlertAsync)
            .WithName("UpdateAlert");

        var publishGroup = endpoints
            .MapGroup("/api/v1/alerts")
            .WithTags("Alerts")
            .RequireAuthorization(AssistancePolicies.PublishAlerts);

        publishGroup.MapPost("/{id:guid}/publish", PublishAlertAsync)
            .WithName("PublishAlert");

        publishGroup.MapPost("/{id:guid}/archive", ArchiveAlertAsync)
            .WithName("ArchiveAlert");

        return endpoints;
    }

    private static async Task<IResult> ListAlertsAsync(
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var items = await dbContext.Alerts
            .AsNoTracking()
            .OrderByDescending(alert => alert.UpdatedAtUtc)
            .Select(alert => ToAlertResponse(alert))
            .ToListAsync(cancellationToken);

        return Results.Ok(items);
    }

    private static async Task<IResult> CreateAlertAsync(
        [FromBody] UpsertAlertRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseCategory(request.Category, out var category)
            || !TryParseSeverity(request.Severity, out var severity))
        {
            return ValidationFailed(
                httpContext,
                categoryErrors: true,
                severityErrors: true);
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var userId))
        {
            return Unauthorized(httpContext);
        }

        var alert = new Alert(
            request.CrisisId,
            request.Title,
            request.Body,
            category,
            severity,
            request.AffectedAreaIds ?? [],
            request.LocationText,
            request.IssuingAuthority,
            request.ExpiresAtUtc,
            userId);

        dbContext.Alerts.Add(alert);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/v1/alerts/{alert.Id}",
            ToAlertResponse(alert));
    }

    private static async Task<IResult> GetAlertAsync(
        Guid id,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var alert = await dbContext.Alerts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return alert is null
            ? Results.NotFound()
            : Results.Ok(ToAlertResponse(alert));
    }

    private static async Task<IResult> UpdateAlertAsync(
        Guid id,
        [FromBody] UpsertAlertRequest request,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!TryParseCategory(request.Category, out var category)
            || !TryParseSeverity(request.Severity, out var severity))
        {
            return ValidationFailed(
                httpContext,
                categoryErrors: true,
                severityErrors: true);
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var userId))
        {
            return Unauthorized(httpContext);
        }

        var alert = await dbContext.Alerts
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (alert is null)
        {
            return Results.NotFound();
        }

        var rowVersionFailure = ApplyRowVersion(
            dbContext,
            alert,
            request.RowVersion);

        if (rowVersionFailure is not null)
        {
            return rowVersionFailure;
        }

        var wasPublished = alert.Status == AlertStatus.Published;
        var priorSnapshot = wasPublished ? alert.CreateSnapshotJson() : null;

        try
        {
            alert.UpdateDraft(
                request.CrisisId,
                request.Title,
                request.Body,
                category,
                severity,
                request.AffectedAreaIds ?? [],
                request.LocationText,
                request.IssuingAuthority,
                request.ExpiresAtUtc);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Alert update failed.",
                detail: ex.Message);
        }

        if (wasPublished && priorSnapshot is not null)
        {
            dbContext.AlertRevisions.Add(
                new AlertRevision(
                    alert.Id,
                    userId,
                    "updated",
                    priorSnapshot));
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ConcurrencyProblem(httpContext);
        }

        return Results.Ok(ToAlertResponse(alert));
    }

    private static async Task<IResult> PublishAlertAsync(
        Guid id,
        HttpContext httpContext,
        AssistanceDbContext dbContext,
        IIntegrationEventSerializer eventSerializer,
        CancellationToken cancellationToken)
    {
        var alert = await dbContext.Alerts
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (alert is null)
        {
            return Results.NotFound();
        }

        try
        {
            alert.Publish(DateTime.UtcNow);
        }
        catch (InvalidOperationException ex)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Publish failed.",
                detail: ex.Message);
        }

        var payload = new AlertPublished(
            alert.Id,
            alert.Severity.ToString(),
            alert.Title,
            alert.Body,
            TargetRole: null,
            Link: $"/news?alertId={alert.Id}");

        var correlationId = Guid.NewGuid();
        var envelope = new IntegrationEventEnvelope<AlertPublished>(
            MessageId: Guid.NewGuid(),
            EventType: IntegrationEventNames.AlertPublished,
            EventVersion: 1,
            OccurredAtUtc: alert.PublishedAtUtc!.Value,
            CorrelationId: correlationId,
            CausationId: correlationId,
            Producer: IntegrationEventProducers.AssistanceService,
            Payload: payload);

        dbContext.OutboxMessages.Add(
            eventSerializer.CreateOutboxMessage(envelope));

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(ToAlertResponse(alert));
    }

    private static async Task<IResult> ArchiveAlertAsync(
        Guid id,
        AssistanceDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var alert = await dbContext.Alerts
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (alert is null)
        {
            return Results.NotFound();
        }

        alert.Archive();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(ToAlertResponse(alert));
    }

    private static AlertResponse ToAlertResponse(Alert alert)
    {
        return new AlertResponse(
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
            alert.ExpiresAtUtc,
            alert.Status.ToString(),
            alert.CreatedByUserId,
            alert.CreatedAtUtc,
            alert.UpdatedAtUtc,
            Convert.ToBase64String(alert.RowVersion));
    }

    private static IResult? ApplyRowVersion(
        AssistanceDbContext dbContext,
        Alert entity,
        string? rowVersion)
    {
        if (string.IsNullOrWhiteSpace(rowVersion))
        {
            return null;
        }

        try
        {
            var bytes = Convert.FromBase64String(rowVersion);
            dbContext.Entry(entity)
                .Property(nameof(Alert.RowVersion))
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
        bool categoryErrors,
        bool severityErrors)
    {
        var errors = new Dictionary<string, string[]>();

        if (categoryErrors)
        {
            errors["category"] = ["Invalid category."];
        }

        if (severityErrors)
        {
            errors["severity"] = ["Invalid severity."];
        }

        return Results.ValidationProblem(
            errors,
            instance: httpContext.Request.Path,
            title: "One or more validation errors occurred.");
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
        out AlertCategory category)
    {
        return Enum.TryParse(value, true, out category);
    }

    private static bool TryParseSeverity(
        string? value,
        out AlertSeverity severity)
    {
        return Enum.TryParse(value, true, out severity);
    }
}

public sealed record UpsertAlertRequest(
    Guid? CrisisId,
    string Title,
    string Body,
    string Category,
    string Severity,
    IReadOnlyCollection<Guid>? AffectedAreaIds,
    string? LocationText,
    string? IssuingAuthority,
    DateTime? ExpiresAtUtc,
    string? RowVersion);

public sealed record AlertResponse(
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
    DateTime? ExpiresAtUtc,
    string Status,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    string RowVersion);