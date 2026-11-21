using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Extensions;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using FluentValidation;
using Elysium.Assistance.Application.AssistanceRequests.Models;

namespace Elysium.Assistance.Api.Endpoints;

public static class AssistanceRequestLifecycleEndpoints
{
    public static IEndpointRouteBuilder
        MapAssistanceRequestLifecycleEndpoints(
            this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(
                "/api/v1/assistance-requests/{id:guid}")
            .WithTags("Assistance Request Lifecycle");

        group.MapPost("/assignments", AssignAsync)
            .WithName("AssignAssistanceRequest")
            .RequireAuthorization(
                AssistancePolicies.Assign)
            .Produces<AssistanceRequestLifecycleResponse>(
                StatusCodes.Status200OK)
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

        group.MapPost("/unassignment", UnassignAsync)
            .WithName("UnassignAssistanceRequest")
            .RequireAuthorization(
                AssistancePolicies.Assign)
            .Produces<AssistanceRequestLifecycleResponse>(
                StatusCodes.Status200OK)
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

        group.MapPost("/transitions", TransitionAsync)
            .WithName("TransitionAssistanceRequest")
            .RequireAuthorization(
                AssistancePolicies.ChangeStatus)
            .Produces<AssistanceRequestLifecycleResponse>(
                StatusCodes.Status200OK)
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

        group.MapPost("/closure", CloseAsync)
            .WithName("CloseAssistanceRequest")
            .RequireAuthorization(
                AssistancePolicies.Close)
            .Produces<AssistanceRequestLifecycleResponse>(
                StatusCodes.Status200OK)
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

        return endpoints;
    }

    private static async Task<IResult> AssignAsync(
        Guid id,
        AssignAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<AssignAssistanceRequestRequest> validator,
        IAssistanceRequestLifecycleService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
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
                out var actorUserId,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.AssignAsync(
            id,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        return MapResult(result, httpContext);
    }

    private static async Task<IResult> UnassignAsync(
        Guid id,
        UnassignAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<UnassignAssistanceRequestRequest> validator,
        IAssistanceRequestLifecycleService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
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
                out var actorUserId,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.UnassignAsync(
            id,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        return MapResult(result, httpContext);
    }

    private static async Task<IResult> TransitionAsync(
        Guid id,
        TransitionAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<TransitionAssistanceRequestRequest> validator,
        IAssistanceRequestLifecycleService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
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
                out var actorUserId,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.TransitionAsync(
            id,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        return MapResult(result, httpContext);
    }

    private static async Task<IResult> CloseAsync(
        Guid id,
        CloseAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<CloseAssistanceRequestRequest> validator,
        IAssistanceRequestLifecycleService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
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
                out var actorUserId,
                out var accessContext))
        {
            return Unauthorized(httpContext);
        }

        var result = await service.CloseAsync(
            id,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        return MapResult(result, httpContext);
    }

    private static async Task<IResult?> ValidateAsync<TRequest>(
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
                "Correct the highlighted fields and retry.",
            instance: httpContext.Request.Path,
            statusCode: StatusCodes.Status400BadRequest,
            title:
                "One or more validation errors occurred.");
    }

    private static bool TryCreateIdentityContext(HttpContext httpContext,out Guid actorUserId,out AssistanceRequestAccessContext accessContext)
    {
        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out actorUserId))
        {
            accessContext = null!;
            return false;
        }

        accessContext =
            CurrentUserIdentity.CreateAccessContext(
                httpContext.User);

        return true;
    }

    private static IResult MapResult(
        AssistanceRequestLifecycleResult result,
        HttpContext httpContext)
    {
        return result.Failure switch
        {
            AssistanceRequestLifecycleFailure.None
                when result.Response is not null =>
                Results.Ok(result.Response),

            AssistanceRequestLifecycleFailure.NotFound =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status404NotFound,
                    title:
                        "Assistance request was not found.",
                    detail:
                        "The requested assistance request " +
                        "could not be found.",
                    instance:
                        httpContext.Request.Path),

            AssistanceRequestLifecycleFailure
                .InvalidOperation =>
                Results.Problem(
                    statusCode:
                        StatusCodes
                            .Status422UnprocessableEntity,
                    title:
                        "Invalid assistance request operation.",
                    detail:
                        result.Error
                        ?? "The requested lifecycle " +
                           "operation is not allowed.",
                    instance:
                        httpContext.Request.Path),

            AssistanceRequestLifecycleFailure
                .ConcurrencyConflict =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status409Conflict,
                    title:
                        "The assistance request has changed.",
                    detail:
                        result.Error
                        ?? "Reload the request and retry.",
                    instance:
                        httpContext.Request.Path),

            _ => Results.Problem(
                statusCode:
                    StatusCodes
                        .Status500InternalServerError,
                title:
                    "Assistance request lifecycle " +
                    "operation failed.",
                instance:
                    httpContext.Request.Path)
        };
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