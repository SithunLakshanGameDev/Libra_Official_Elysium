using System.Text.Json;
using Elysium.Resources.Api.Middleware;
using Elysium.Resources.Application.Exceptions;
using FluentValidation;

namespace Elysium.Resources.Api.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException validationException)
        {
            await WriteProblemAsync(
                context,
                status: 400,
                title: "One or more validation errors occurred.",
                type: "https://docs.elysium.local/problems/validation",
                detail: "Correct the highlighted fields and retry.",
                errors: validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
        catch (ResourceServiceException serviceException)
        {
            await WriteProblemAsync(
                context,
                status: serviceException.StatusCode,
                title: GetTitle(serviceException.StatusCode),
                type: serviceException.ProblemType,
                detail: serviceException.Message);
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int status,
        string title,
        string type,
        string detail,
        Dictionary<string, string[]>? errors = null)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var correlationId = context.Items[CorrelationIdMiddleware.ItemKey]?.ToString()
            ?? Guid.NewGuid().ToString();

        var problem = new Dictionary<string, object?>
        {
            ["type"] = type,
            ["title"] = title,
            ["status"] = status,
            ["detail"] = detail,
            ["instance"] = context.Request.Path.Value,
            ["correlationId"] = correlationId
        };

        if (errors is not null)
        {
            problem["errors"] = errors;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }

    private static string GetTitle(int status) => status switch
    {
        404 => "The requested resource was not found.",
        409 => "The request conflicts with the current state.",
        422 => "The request is not valid for the current state.",
        _ => "The request could not be completed."
    };
}