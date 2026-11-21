using Elysium.Assistance.Api.Extensions;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Contracts.AssistanceRequests;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;

namespace Elysium.Assistance.Api.Endpoints;

public static class AssistanceRequestEndpoints
{
    public static IEndpointRouteBuilder
        MapAssistanceRequestEndpoints(
            this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/v1/assistance-requests")
            .WithTags("Assistance Requests");

        group.MapPost("/", SubmitAsync)
            .WithName("SubmitAssistanceRequest")
            .RequireAuthorization(AssistancePolicies.Submit)
            .Produces<AssistanceRequestCreatedResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetAssistanceRequestById")
            .RequireAuthorization(AssistancePolicies.Read)
            .Produces<AssistanceRequestDetailsResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/", ListAsync)
            .WithName("ListAssistanceRequests")
            .RequireAuthorization(AssistancePolicies.Read)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:guid}/history", GetHistoryAsync)
            .WithName("GetAssistanceRequestStatusHistory")
            .RequireAuthorization(AssistancePolicies.Read)
            .Produces<IReadOnlyCollection<AssistanceRequestStatusHistoryResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult> SubmitAsync(
        SubmitAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<SubmitAssistanceRequestRequest> validator,
        IAssistanceRequestService service,
        CancellationToken cancellationToken)
    {
        var validationResult =
            await validator.ValidateAsync(
                request,
                cancellationToken);

        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(
                validationResult.ToErrorDictionary(),
                detail:
                    "Correct the highlighted fields and retry.",
                instance: httpContext.Request.Path,
                statusCode:
                    StatusCodes.Status400BadRequest,
                title:
                    "One or more validation errors occurred.");
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var requesterUserId))
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status401Unauthorized,
                title: "Authentication is required.",
                detail:
                    "A valid user identifier is required.",
                instance: httpContext.Request.Path);
        }

        var result = await service.SubmitAsync(
            request,
            requesterUserId,
            cancellationToken);

        if (result.Failure ==
            SubmissionFailure.CrisisNotFound)
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status404NotFound,
                title: "Crisis was not found.",
                detail:
                    "The specified crisis does not exist.",
                instance: httpContext.Request.Path);
        }

        if (result.Failure ==
            SubmissionFailure
                .OperationalAreaDoesNotBelongToCrisis)
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status400BadRequest,
                title: "Invalid operational area.",
                detail:
                    "The operational area does not belong " +
                    "to the specified crisis.",
                instance: httpContext.Request.Path);
        }

        if (!result.IsSuccess || result.Response is null)
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status500InternalServerError,
                title:
                    "Assistance request submission failed.",
                instance: httpContext.Request.Path);
        }

        return Results.CreatedAtRoute(
            "GetAssistanceRequestById",
            new { id = result.Response.Id },
            result.Response);
    }

    private static async Task<IResult> GetByIdAsync(
        Guid id,
        HttpContext httpContext,
        IAssistanceRequestService service,
        CancellationToken cancellationToken)
    {
        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var currentUserId))
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status401Unauthorized,
                title: "Authentication is required.",
                detail:
                    "A valid user identifier is required.",
                instance: httpContext.Request.Path);
        }

        // Keep owner-only access until the Identity lead
        // confirms the read-all policy or permission claim.
        var accessContext =
            CurrentUserIdentity.CreateAccessContext(httpContext.User);

        var result = await service.GetByIdAsync(
            id,
            accessContext,
            cancellationToken);

        return result.Failure switch
        {
            RequestDetailsFailure.NotFound
                or RequestDetailsFailure.Forbidden =>
                Results.Problem(
                    statusCode:
                        StatusCodes.Status404NotFound,
                    title:
                        "Assistance request was not found.",
                    detail:
                        "The requested assistance request could not be found.",
                    instance:
                        httpContext.Request.Path),

            _ when result.Response is not null =>
                Results.Ok(result.Response),

            _ => Results.Problem(
                statusCode:
                    StatusCodes.Status500InternalServerError,
                title:
                    "Assistance request retrieval failed.",
                instance:
                    httpContext.Request.Path)
        };
    }


    private static async Task<IResult> ListAsync(
    [AsParameters]
    ListAssistanceRequestsRequest request,
    HttpContext httpContext,
    IValidator<ListAssistanceRequestsRequest> validator,
    IAssistanceRequestService service,
    CancellationToken cancellationToken)
    {
        var validationResult =
            await validator.ValidateAsync(
                request,
                cancellationToken);

        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(
                validationResult.ToErrorDictionary(),
                detail:
                    "Correct the highlighted fields and retry.",
                instance: httpContext.Request.Path,
                statusCode:
                    StatusCodes.Status400BadRequest,
                title:
                    "One or more validation errors occurred.");
        }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out _))
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status401Unauthorized,
                title: "Authentication is required.",
                detail:
                    "A valid subject claim is required.",
                instance: httpContext.Request.Path);
        }

        var accessContext =
            CurrentUserIdentity.CreateAccessContext(
                httpContext.User);

        var response = await service.ListAsync(
            request,
            accessContext,
            cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> GetHistoryAsync(
    Guid id,
    HttpContext httpContext,
    IAssistanceRequestService service,
    CancellationToken cancellationToken)
    {
        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out _))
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

        var accessContext =
            CurrentUserIdentity.CreateAccessContext(
                httpContext.User);

        var result = await service.GetHistoryAsync(
            id,
            accessContext,
            cancellationToken);

        if (!result.IsSuccess || result.Items is null)
        {
            return Results.Problem(
                statusCode:
                    StatusCodes.Status404NotFound,
                title:
                    "Assistance request was not found.",
                detail:
                    "The requested assistance request " +
                    "could not be found.",
                instance:
                    httpContext.Request.Path);
        }

        return Results.Ok(result.Items);
    }
}