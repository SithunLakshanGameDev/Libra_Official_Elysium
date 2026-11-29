using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Application.AssistanceRequests.Escalations;
using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;
using FluentValidation;
using static Elysium.Assistance.Api.Extensions.EndpointHelpers;

namespace Elysium.Assistance.Api.Endpoints;

public static class AssistanceRequestEscalationEndpoints
{
    public static IEndpointRouteBuilder
        MapAssistanceRequestEscalationEndpoints(
            this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(
                "/api/v1/assistance-requests/{id:guid}/escalations")
            .WithTags("Assistance Request Escalations");

        group.MapPost("/", CreateAsync)
            .WithName("CreateAssistanceRequestEscalation")
            .RequireAuthorization(
                AssistancePolicies.Escalate)
            .Produces<AssistanceRequestEscalationResponse>(
                StatusCodes.Status201Created)
            .ProducesProblems(
                StatusCodes.Status400BadRequest,
                StatusCodes.Status401Unauthorized,
                StatusCodes.Status403Forbidden,
                StatusCodes.Status404NotFound,
                StatusCodes.Status409Conflict,
                StatusCodes.Status422UnprocessableEntity);

        group.MapGet("/", ListAsync)
            .WithName("ListAssistanceRequestEscalations")
            .RequireAuthorization(
                AssistancePolicies.Read)
            .Produces<IReadOnlyCollection<
                AssistanceRequestEscalationResponse>>(
                    StatusCodes.Status200OK)
            .ProducesProblems(
                StatusCodes.Status401Unauthorized,
                StatusCodes.Status403Forbidden,
                StatusCodes.Status404NotFound);

        group.MapPost(
                "/{escalationId:guid}/resolution",
                ResolveAsync)
            .WithName("ResolveAssistanceRequestEscalation")
            .RequireAuthorization(
                AssistancePolicies.ResolveEscalation)
            .Produces<AssistanceRequestEscalationResponse>(
                StatusCodes.Status200OK)
            .ProducesProblems(
                StatusCodes.Status400BadRequest,
                StatusCodes.Status401Unauthorized,
                StatusCodes.Status403Forbidden,
                StatusCodes.Status404NotFound,
                StatusCodes.Status422UnprocessableEntity);

        return endpoints;
    }

    private static async Task<IResult> CreateAsync(
        Guid id,
        CreateAssistanceRequestEscalationRequest request,
        HttpContext httpContext,
        IValidator<
            CreateAssistanceRequestEscalationRequest> validator,
        IAssistanceRequestEscalationService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
            request,
            validator,
            httpContext,
            cancellationToken);

        if (validationFailure is not null)
        {  return validationFailure; }

        if (!TryCreateIdentityContext(
                httpContext,
                out var actorUserId,
                out var accessContext))
        { return Unauthorized(httpContext); }

        var result = await service.CreateAsync(
            id,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        if (result.IsSuccess && result.Response is not null)
        {
            return Results.Created(
                $"/api/v1/assistance-requests/{id}" +
                $"/escalations/{result.Response.Id}",
                result.Response);
        }

        return MapFailure(result, httpContext);
    }

    private static async Task<IResult> ListAsync(
        Guid id,
        HttpContext httpContext,
        IAssistanceRequestEscalationService service,
        CancellationToken cancellationToken)
    {
        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        { return Unauthorized(httpContext); }

        var result = await service.ListAsync(
            id,
            accessContext,
            cancellationToken);

        if (!result.IsSuccess || result.Items is null)
        { return NotFound(httpContext); }

        return Results.Ok(result.Items);
    }

    private static async Task<IResult> ResolveAsync(
        Guid id,
        Guid escalationId,
        ResolveAssistanceRequestEscalationRequest request,
        HttpContext httpContext,
        IValidator<
            ResolveAssistanceRequestEscalationRequest> validator,
        IAssistanceRequestEscalationService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
            request,
            validator,
            httpContext,
            cancellationToken);

        if (validationFailure is not null)
        { return validationFailure; }

        if (!TryCreateIdentityContext(
                httpContext,
                out var actorUserId,
                out var accessContext))
        { return Unauthorized(httpContext); }

        var result = await service.ResolveAsync(
            id,
            escalationId,
            request,
            actorUserId,
            accessContext,
            cancellationToken);

        if (result.IsSuccess && result.Response is not null)
        {
            return Results.Ok(result.Response);
        }

        return MapFailure(result, httpContext);
    }

    private static IResult MapFailure(
        AssistanceRequestEscalationResult result,
        HttpContext httpContext)
    {
        return result.Failure switch
        {
            AssistanceRequestEscalationFailure.NotFound =>
                NotFound(httpContext),

            AssistanceRequestEscalationFailure.Conflict =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status409Conflict,
                    title:
                        "An unresolved escalation already exists.",
                    detail:
                        result.Error
                        ?? "Resolve the current escalation " +
                           "before creating another.",
                    instance:
                        httpContext.Request.Path),

            AssistanceRequestEscalationFailure.InvalidOperation =>
                Results.Problem(
                    statusCode:
                        StatusCodes
                            .Status422UnprocessableEntity,
                    title:
                        "Invalid escalation operation.",
                    detail:
                        result.Error
                        ?? "The escalation operation " +
                           "is not allowed.",
                    instance:
                        httpContext.Request.Path),

            _ => Results.Problem(
                statusCode:
                    StatusCodes
                        .Status500InternalServerError,
                title:
                    "Assistance request escalation failed.",
                instance:
                    httpContext.Request.Path)
        };
    }

    private static IResult NotFound(
        HttpContext httpContext)
    {
        return Results.Problem(
            statusCode:
                StatusCodes.Status404NotFound,
            title:
                "Assistance request or escalation " +
                "was not found.",
            detail:
                "The requested resource could not " +
                "be found.",
            instance:
                httpContext.Request.Path);
    }
}
