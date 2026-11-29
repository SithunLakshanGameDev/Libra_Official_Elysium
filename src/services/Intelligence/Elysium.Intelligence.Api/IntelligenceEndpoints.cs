using Elysium.Intelligence.Application.Mapping;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Api;

public static class IntelligenceEndpoints
{
    public static IEndpointRouteBuilder MapIntelligenceEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/recommendations/{id:guid}/reviews", Review)
            .WithName("ReviewRecommendation")
            .WithTags("Recommendations");

        app.MapGet("/api/v1/audit-records", ListAudits)
            .WithName("ListAuditRecords")
            .WithTags("Audit");

        app.MapPost("/api/v1/notifications/email", SendEmail)
            .WithName("SendEmailNotification")
            .WithTags("Notifications");

        app.MapPost("/api/v1/locations/lookup", LookupLocation)
            .WithName("LookupLocation")
            .WithTags("Mapping");

        return app;
    }

    private static async Task<IResult> Review(
        Guid id,
        ReviewRecommendationRequest? request,
        AdvisoryRecommendationService recommendations,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!ActorAccess.TryGetRole(http, out var role))
        {
            return ApiProblems.Unauthorized(http, "Authentication is required.");
        }

        if (!ActorAccess.CanReview(role))
        {
            return ApiProblems.Forbidden(http, "An authorised reviewer role is required.");
        }

        if (request is null)
        {
            return ApiProblems.Validation(http, "request", "Request body is required.");
        }

        // This endpoint remains intentionally constrained to terminal decisions.
        if (request.Decision is ReviewDecision.Modified or ReviewDecision.Deferred)
        {
            return ApiProblems.Unprocessable(
                http,
                "This endpoint accepts only Approved or Rejected decisions. Use the event workflow for Modified or Deferred.");
        }

        try
        {
            var decision = await recommendations.ReviewAsync(
                id,
                request.ReviewerUserId,
                request.Decision,
                request.ReviewerIsAuthorised,
                request.OverrideReason,
                ActorAccess.CorrelationId(http),
                cancellationToken);

            return Results.Ok(new ReviewRecommendationResponse(
                decision.Review.Id,
                decision.Recommendation.Id,
                decision.OriginalStatus,
                decision.Recommendation.Status,
                decision.Review.Decision,
                decision.Review.ReviewerUserId,
                decision.Review.OverrideReason,
                AsUtc(decision.Review.ReviewedAtUtc)));
        }
        catch (UnauthorizedAccessException)
        {
            return ApiProblems.Forbidden(http, "Authorised human review is required.");
        }
        catch (KeyNotFoundException)
        {
            return ApiProblems.NotFound(http, "Recommendation was not found.");
        }
        catch (InvalidOperationException)
        {
            return ApiProblems.Conflict(http, "This recommendation has already been reviewed.");
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
    }

    private static async Task<IResult> ListAudits(
        string? subjectType,
        Guid? subjectId,
        int? skip,
        int? take,
        AdvisoryRecommendationService recommendations,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!ActorAccess.TryGetRole(http, out var role))
        {
            return ApiProblems.Unauthorized(http, "Authentication is required.");
        }

        if (!ActorAccess.CanReadAudit(role))
        {
            return ApiProblems.Forbidden(http, "An auditor role is required.");
        }

        try
        {
            var records = await recommendations.ListAuditsAsync(
                subjectType ?? string.Empty,
                subjectId,
                skip ?? 0,
                take ?? 50,
                cancellationToken);

            return Results.Ok(records.Select(ToAuditResponse).ToArray());
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
    }

    private static async Task<IResult> SendEmail(
        SendEmailRequest? request,
        EmailDeliveryService emails,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (!ActorAccess.TryGetRole(http, out var role))
        {
            return ApiProblems.Unauthorized(http, "Authentication is required.");
        }

        if (!ActorAccess.CanSendCommunication(role))
        {
            return ApiProblems.Forbidden(http, "An authorised coordinator role is required.");
        }

        if (request is null)
        {
            return ApiProblems.Validation(http, "request", "Request body is required.");
        }

        if (!ActorAccess.TryGetActorId(http, out var actorId))
        {
            return ApiProblems.Validation(http, "X-Actor-Id", "Actor ID is required.");
        }

        try
        {
            var result = await emails.SendAsync(
                new EmailSendCommand(
                    request.IdempotencyKey ?? string.Empty,
                    request.Recipient ?? string.Empty,
                    request.TemplateKey ?? string.Empty,
                    request.SubjectType ?? string.Empty,
                    request.SubjectId,
                    request.Tokens),
                actorId,
                ActorAccess.CorrelationId(http),
                cancellationToken);

            return Results.Ok(new SendEmailResponse(
                result.AttemptId,
                result.Status,
                result.AttemptCount,
                result.Duplicate,
                result.IsTerminal,
                result.FailureReason));
        }
        catch (EmailConflictException)
        {
            return ApiProblems.Conflict(http, "This idempotency key was already used for a different email.");
        }
        catch (ArgumentException exception)
        {
            return ApiProblems.FromArgument(http, exception);
        }
    }

    private static async Task<IResult> LookupLocation(
        LocationLookupRequest? request,
        FallbackMappingService mapping,
        HttpContext http,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return ApiProblems.Validation(http, "request", "Request body is required.");
        }

        try
        {
            var decision = await mapping.LookupAsync(
                request.Latitude,
                request.Longitude,
                request.StoredLatitude,
                request.StoredLongitude,
                cancellationToken);

            return Results.Ok(new LocationLookupResponse(
                decision.Located,
                decision.Latitude,
                decision.Longitude,
                decision.Source,
                decision.Message));
        }
        catch (ArgumentOutOfRangeException)
        {
            return ApiProblems.Validation(http, "latitude", "Coordinates are outside the WGS84 range.");
        }
        catch (MappingUnavailableException)
        {
            return ApiProblems.Unavailable(
                http,
                "The mapping provider did not respond and no stored coordinates were available.");
        }
    }

    private static AuditRecordResponse ToAuditResponse(AuditRecord record)
    {
        return new AuditRecordResponse(
            record.Id,
            record.ActorId,
            record.Action,
            record.SubjectType,
            record.SubjectId,
            record.PayloadSummary,
            AsUtc(record.OccurredAtUtc),
            record.CorrelationId);
    }

    private static DateTime AsUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}

public sealed record ReviewRecommendationRequest(
    Guid ReviewerUserId,
    ReviewDecision Decision,
    bool ReviewerIsAuthorised,
    string? OverrideReason);

public sealed record ReviewRecommendationResponse(
    Guid ReviewId,
    Guid RecommendationId,
    RecommendationStatus OriginalStatus,
    RecommendationStatus FinalStatus,
    ReviewDecision Decision,
    Guid ReviewerUserId,
    string? OverrideReason,
    DateTime ReviewedAtUtc);

public sealed record AuditRecordResponse(
    Guid Id,
    Guid ActorId,
    string Action,
    string SubjectType,
    Guid SubjectId,
    string PayloadSummary,
    DateTime OccurredAtUtc,
    string? CorrelationId);

public sealed record SendEmailRequest(
    string? IdempotencyKey,
    string? Recipient,
    string? TemplateKey,
    string? SubjectType,
    Guid SubjectId,
    Dictionary<string, string>? Tokens);

public sealed record SendEmailResponse(
    Guid AttemptId,
    Elysium.Intelligence.Domain.Notifications.NotificationDeliveryStatus Status,
    int AttemptCount,
    bool Duplicate,
    bool IsTerminal,
    string? FailureReason);

public sealed record LocationLookupRequest(
    decimal? Latitude,
    decimal? Longitude,
    decimal? StoredLatitude,
    decimal? StoredLongitude);

public sealed record LocationLookupResponse(
    bool Located,
    decimal? Latitude,
    decimal? Longitude,
    string Source,
    string? Message);

internal static class ActorAccess
{
    public static bool CanReview(string role)
    {
        return role is "Reviewer" or "Coordinator";
    }

    public static bool CanReadAudit(string role)
    {
        return role is "Auditor" or "Coordinator";
    }

    public static bool CanSendCommunication(string role)
    {
        return role is "Coordinator";
    }

    public static bool TryGetRole(HttpContext http, out string role)
    {
        role = http.Request.Headers["X-Actor-Role"].FirstOrDefault()?.Trim() ?? string.Empty;
        return role.Length > 0;
    }

    public static bool TryGetActorId(HttpContext http, out Guid actorId)
    {
        var raw = http.Request.Headers["X-Actor-Id"].FirstOrDefault();
        return Guid.TryParse(raw, out actorId) && actorId != Guid.Empty;
    }

    public static string CorrelationId(HttpContext http)
    {
        return http.Items["CorrelationId"] as string ?? Guid.NewGuid().ToString();
    }

}

internal static class ApiProblems
{
    public static IResult FromArgument(HttpContext http, ArgumentException exception)
    {
        var field = string.IsNullOrWhiteSpace(exception.ParamName) ? "request" : exception.ParamName;
        var message = exception.Message;
        const string marker = " (Parameter '";
        var markerIndex = message.IndexOf(marker, StringComparison.Ordinal);
        if (markerIndex >= 0)
        {
            message = message[..markerIndex];
        }

        return Validation(http, field, message.Trim());
    }

    public static IResult Validation(HttpContext http, string field, string message)
    {
        return Problem(http, StatusCodes.Status400BadRequest, "One or more validation errors occurred.", "Correct the highlighted fields and retry.", field, message);
    }

    public static IResult Forbidden(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status403Forbidden, "You are not allowed to perform this action.", detail, null, null);
    }

    public static IResult Unauthorized(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status401Unauthorized, "Authentication is required.", detail, null, null);
    }

    public static IResult NotFound(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status404NotFound, "The record was not found.", detail, null, null);
    }

    public static IResult Conflict(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status409Conflict, "The request conflicts with the current state.", detail, null, null);
    }

    public static IResult Unavailable(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status503ServiceUnavailable, "A required provider is unavailable.", detail, null, null);
    }

    public static IResult Unprocessable(HttpContext http, string detail)
    {
        return Problem(http, StatusCodes.Status422UnprocessableEntity, "The request is syntactically valid but cannot be processed.", detail, null, null);
    }

    private static IResult Problem(
        HttpContext http,
        int status,
        string title,
        string detail,
        string? field,
        string? message)
    {
        var extensions = new Dictionary<string, object?>
        {
            ["correlationId"] = ActorAccess.CorrelationId(http)
        };

        if (field is not null && message is not null)
        {
            extensions["errors"] = new Dictionary<string, string[]>
            {
                [field] = [message]
            };
        }

        return Results.Problem(
            title: title,
            detail: detail,
            statusCode: status,
            type: "https://docs.elysium.local/problems/request",
            instance: http.Request.Path.Value,
            extensions: extensions);
    }
}
