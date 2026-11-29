using Elysium.Assistance.Api.Identity;
using Elysium.Assistance.Application.AssistanceRequests.Models;
using FluentValidation;

namespace Elysium.Assistance.Api.Extensions;


// validation, caller identity and the standard 401 response.
internal static class EndpointHelpers
{
    public static async Task<IResult?> ValidateAsync<TRequest>(
        TRequest request,
        IValidator<TRequest> validator,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var validationResult =
            await validator.ValidateAsync(request, cancellationToken);

        if (validationResult.IsValid)
        { return null; }

        return Results.ValidationProblem(
            validationResult.ToErrorDictionary(),
            detail: "Correct the highlighted fields and retry.",
            instance: httpContext.Request.Path,
            statusCode: StatusCodes.Status400BadRequest,
            title: "One or more validation errors occurred.");
    }

    public static bool TryCreateIdentityContext(
        HttpContext httpContext,
        out Guid actorUserId,
        out AssistanceRequestAccessContext accessContext)
    {
        if (!CurrentUserIdentity.TryGetUserId(
                httpContext.User,
                out actorUserId))
        {
            accessContext = null!;
            return false;
        }

        accessContext = CurrentUserIdentity.CreateAccessContext(httpContext.User);

        return true;
    }

    public static IResult Unauthorized(
        HttpContext httpContext,
        string detail = "A valid subject claim is required.")
    {
        return Results.Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: "Authentication is required.",
            detail: detail,
            instance: httpContext.Request.Path);
    }

    // Declares several problem responses in one call. 400 is documented

    public static RouteHandlerBuilder ProducesProblems(
        this RouteHandlerBuilder builder,
        params int[] statusCodes)
    {
        foreach (var statusCode in statusCodes)
        {
            _ = statusCode == StatusCodes.Status400BadRequest
                ? builder.ProducesValidationProblem(statusCode)
                : builder.ProducesProblem(statusCode);
        }

        return builder;
    }
}
