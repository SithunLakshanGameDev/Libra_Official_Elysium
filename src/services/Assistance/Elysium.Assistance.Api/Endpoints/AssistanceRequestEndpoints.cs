using Elysium.Assistance.Api.Extensions;
using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Contracts.AssistanceRequests;
using FluentValidation;
using static Elysium.Assistance.Api.Extensions.EndpointHelpers;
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
            .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status401Unauthorized, StatusCodes.Status404NotFound);

        group.MapGet("/{id:guid}", GetByIdAsync)
            .WithName("GetAssistanceRequestById")
            .RequireAuthorization(AssistancePolicies.Read)
            .Produces<AssistanceRequestDetailsResponse>(StatusCodes.Status200OK)
            .ProducesProblems(StatusCodes.Status401Unauthorized, StatusCodes.Status404NotFound);

        group.MapGet("/", ListAsync)
            .WithName("ListAssistanceRequests")
            .RequireAuthorization(AssistancePolicies.Read)
            .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status401Unauthorized);

        group.MapGet("/{id:guid}/history", GetHistoryAsync)
            .WithName("GetAssistanceRequestStatusHistory")
            .RequireAuthorization(AssistancePolicies.Read)
            .Produces<IReadOnlyCollection<AssistanceRequestStatusHistoryResponse>>(StatusCodes.Status200OK)
            .ProducesProblems(StatusCodes.Status401Unauthorized, StatusCodes.Status403Forbidden, StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult> SubmitAsync(
        SubmitAssistanceRequestRequest request,
        HttpContext httpContext,
        IValidator<SubmitAssistanceRequestRequest> validator,
        IAssistanceRequestService service,
        CancellationToken cancellationToken)
    {
        var validationFailure = await ValidateAsync(
            request,
            validator,
            httpContext,
            cancellationToken);

        if (validationFailure is not null)
        { return validationFailure; }

        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out var requesterUserId))
        { return Unauthorized(httpContext,"A valid user identifier is required."); }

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
        // Keep owner-only access until the Identity lead
        // confirms the read-all policy or permission claim.

        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        { return Unauthorized(httpContext,"A valid user identifier is required."); }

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
        var validationFailure = await ValidateAsync(
            request,
            validator,
            httpContext,
            cancellationToken);

        if (validationFailure is not null)
        { return validationFailure; }

        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        { return Unauthorized(httpContext); }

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
        if (!TryCreateIdentityContext(
                httpContext,
                out _,
                out var accessContext))
        { return Unauthorized(httpContext); }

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