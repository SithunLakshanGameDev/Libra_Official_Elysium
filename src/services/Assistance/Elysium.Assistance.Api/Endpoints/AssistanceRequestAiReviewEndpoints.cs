using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Extensions;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using FluentValidation;

namespace Elysium.Assistance.Api.Endpoints;

public static class AssistanceRequestAiReviewEndpoints
{
    public static IEndpointRouteBuilder
        MapAssistanceRequestAiReviewEndpoints(
            this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(
                "/api/v1/assistance-requests/{id:guid}")
            .WithTags("Assistance Request AI Reviews");

        group.MapPost(
                "/ai-recommendations",
                CaptureRecommendationAsync)
            .WithName(
                "CaptureAssistanceRequestAiRecommendation")
            .RequireAuthorization(
                AssistancePolicies
                    .CaptureAiRecommendation)
            .Produces<AiRecommendationResponse>(
                StatusCodes.Status201Created)
            .ProducesValidationProblem(
                StatusCodes.Status400BadRequest)
            .ProducesProblem(
                StatusCodes.Status401Unauthorized)
            .ProducesProblem(
                StatusCodes.Status403Forbidden)
            .ProducesProblem(
                StatusCodes.Status404NotFound)
            .ProducesProblem(
                StatusCodes.Status409Conflict);

        group.MapPost(
                "/ai-reviews",
                SubmitReviewAsync)
            .WithName(
                "SubmitAssistanceRequestAiReview")
            .RequireAuthorization(
                AssistancePolicies
                    .ReviewAiRecommendation)
            .Produces<AiReviewResponse>(
                StatusCodes.Status201Created)
            .ProducesValidationProblem(
                StatusCodes.Status400BadRequest)
            .ProducesProblem(
                StatusCodes.Status401Unauthorized)
            .ProducesProblem(
                StatusCodes.Status403Forbidden)
            .ProducesProblem(
                StatusCodes.Status404NotFound)
            .ProducesProblem(
                StatusCodes.Status409Conflict)
            .ProducesProblem(
                StatusCodes.Status422UnprocessableEntity);

        group.MapGet(
                "/ai-reviews",
                ListReviewsAsync)
            .WithName(
                "ListAssistanceRequestAiReviews")
            .RequireAuthorization(
                AssistancePolicies.ReadAiReviews)
            .Produces<IReadOnlyCollection<
                AiReviewResponse>>(
                    StatusCodes.Status200OK)
            .ProducesProblem(
                StatusCodes.Status401Unauthorized)
            .ProducesProblem(
                StatusCodes.Status403Forbidden)
            .ProducesProblem(
                StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult>
        CaptureRecommendationAsync(
            Guid id,
            CaptureAiRecommendationRequest request,
            HttpContext httpContext,
            IValidator<
                CaptureAiRecommendationRequest> validator,
            IAssistanceRequestAiReviewService service,
            CancellationToken cancellationToken)
    {
        request = request with
        {
            CorrelationId =
                GetCorrelationId(
                    httpContext,
                    request.CorrelationId)
        };

        var validationFailure =
            await ValidateAsync(
                request,
                validator,
                httpContext,
                cancellationToken);

        if (validationFailure is not null)
        {
            return validationFailure;
        }

        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.CaptureAsync(
            id,
            request,
            accessContext,
            cancellationToken);

        if (result.IsSuccess
            && result.Response is not null)
        {
            return Results.Created(
                $"/api/v1/assistance-requests/{id}" +
                "/ai-recommendations/" +
                result.Response.Id,
                result.Response);
        }

        return result.Failure switch
        {
            AiRecommendationCaptureFailure.NotFound =>
                NotFound(httpContext),

            AiRecommendationCaptureFailure.Conflict =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status409Conflict,
                    title:
                        "AI recommendation conflict.",
                    detail:
                        result.Error
                        ?? "The AI recommendation has " +
                           "already been captured.",
                    instance:
                        httpContext.Request.Path),

            _ => Results.Problem(
                statusCode:
                    StatusCodes
                        .Status500InternalServerError,
                title:
                    "AI recommendation capture failed.",
                instance:
                    httpContext.Request.Path)
        };
    }

    private static async Task<IResult>
        SubmitReviewAsync(
            Guid id,
            SubmitAiReviewRequest request,
            HttpContext httpContext,
            IValidator<SubmitAiReviewRequest> validator,
            IAssistanceRequestAiReviewService service,
            CancellationToken cancellationToken)
    {
        request = request with
        {
            CorrelationId =
                GetCorrelationId(
                    httpContext,
                    request.CorrelationId)
        };

        var validationFailure =
            await ValidateAsync(
                request,
                validator,
                httpContext,
                cancellationToken);

        if (validationFailure is not null)
        {
            return validationFailure;
        }

        if (!TryCreateIdentityContext(
                httpContext,
                out var reviewerUserId,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.SubmitReviewAsync(
            id,
            request,
            reviewerUserId,
            accessContext,
            cancellationToken);

        if (result.IsSuccess
            && result.Response is not null)
        {
            return Results.Created(
                $"/api/v1/assistance-requests/{id}" +
                "/ai-reviews/" +
                result.Response.Id,
                result.Response);
        }

        return MapReviewFailure(
            result,
            httpContext);
    }

    private static async Task<IResult>
        ListReviewsAsync(
            Guid id,
            HttpContext httpContext,
            IAssistanceRequestAiReviewService service,
            CancellationToken cancellationToken)
    {
        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.ListReviewsAsync(
            id,
            accessContext,
            cancellationToken);

        if (!result.IsSuccess
            || result.Items is null)
        {
            return NotFound(httpContext);
        }

        return Results.Ok(result.Items);
    }

    private static async Task<IResult?>
        ValidateAsync<TRequest>(
            TRequest request,
            IValidator<TRequest> validator,
            HttpContext httpContext,
            CancellationToken cancellationToken)
    {
        var validationResult =
            await validator.ValidateAsync(
                request,
                cancellationToken);

        if (validationResult.IsValid)
        {
            return null;
        }

        return Results.ValidationProblem(
            validationResult.ToErrorDictionary(),
            detail:
                "Correct the highlighted fields " +
                "and retry.",
            instance:
                httpContext.Request.Path,
            statusCode:
                StatusCodes.Status400BadRequest,
            title:
                "One or more validation errors occurred.");
    }

    private static bool TryCreateIdentityContext(
        HttpContext httpContext,
        out Guid userId,
        out AssistanceRequestAccessContext
            accessContext)
    {
        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out userId))
        {
            accessContext = null!;
            return false;
        }

        accessContext =
            CurrentUserIdentity.CreateAccessContext(
                httpContext.User);

        return true;
    }

    private static IResult MapReviewFailure(
        AssistanceRequestAiReviewOperationResult result,
        HttpContext httpContext)
    {
        return result.Failure switch
        {
            AssistanceRequestAiReviewFailure.NotFound =>
                NotFound(httpContext),

            AssistanceRequestAiReviewFailure.Conflict
                or AssistanceRequestAiReviewFailure
                    .ConcurrencyConflict =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status409Conflict,
                    title:
                        "AI review conflict.",
                    detail:
                        result.Error
                        ?? "Reload the request and retry.",
                    instance:
                        httpContext.Request.Path),

            AssistanceRequestAiReviewFailure
                .InvalidOperation =>
                Results.Problem(
                    statusCode:
                        StatusCodes
                            .Status422UnprocessableEntity,
                    title:
                        "Invalid AI review operation.",
                    detail:
                        result.Error
                        ?? "The requested review " +
                           "operation is not allowed.",
                    instance:
                        httpContext.Request.Path),

            _ => Results.Problem(
                statusCode:
                    StatusCodes
                        .Status500InternalServerError,
                title:
                    "AI review operation failed.",
                instance:
                    httpContext.Request.Path)
        };
    }

    private static Guid GetCorrelationId(
    HttpContext httpContext,
    Guid requestCorrelationId)
    {
        if (httpContext.Items.TryGetValue(
                "CorrelationId",
                out var contextValue)
            && Guid.TryParse(
                contextValue?.ToString(),
                out var contextCorrelationId))
        {
            return contextCorrelationId;
        }

        if (httpContext.Request.Headers.TryGetValue(
                "X-Correlation-Id",
                out var headerValue)
            && Guid.TryParse(
                headerValue.ToString(),
                out var headerCorrelationId))
        {
            return headerCorrelationId;
        }

        return requestCorrelationId != Guid.Empty
            ? requestCorrelationId
            : Guid.NewGuid();
    }

    private static IResult NotFound(
        HttpContext httpContext)
    {
        return Results.Problem(
            statusCode:
                StatusCodes.Status404NotFound,
            title:
                "Assistance request or AI " +
                "recommendation was not found.",
            detail:
                "The requested resource could not " +
                "be found.",
            instance:
                httpContext.Request.Path);
    }

    private static IResult Unauthorized(
        HttpContext httpContext)
    {
        return Results.Problem(
            statusCode:
                StatusCodes.Status401Unauthorized,
            title:
                "Authentication is required.",
            detail:
                "A valid subject claim is required.",
            instance:
                httpContext.Request.Path);
    }
}