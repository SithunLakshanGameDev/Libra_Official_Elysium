using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Features.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Features.Settings;

/// <summary>Shared plumbing for settings controllers: caller identity and RFC 7807 responses.</summary>
[ApiController]
[Authorize(Policy = SettingsPolicies.Self)]
[Tags("Settings")]
public abstract class SettingsControllerBase : ControllerBase
{
    protected string? CallerId => User.FindFirst("sub")?.Value;

    protected Guid? CallerSessionId =>
        Guid.TryParse(User.FindFirst("sid")?.Value, out var sessionId) ? sessionId : null;

    protected IActionResult ToActionResult<T>(SettingsResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Outcome switch
        {
            SettingsOutcome.Success => onSuccess(result.Value!),
            SettingsOutcome.NotFound => Problem(
                StatusCodes.Status404NotFound,
                "The account was not found.",
                "The account no longer exists or is inactive."),
            SettingsOutcome.InvalidState => Problem(
                StatusCodes.Status422UnprocessableEntity,
                "The request could not be completed.",
                result.Detail),
            SettingsOutcome.ValidationFailed => ValidationProblem(result.Errors),
            _ => Problem(StatusCodes.Status500InternalServerError, "An unexpected error occurred.", null)
        };

    protected IActionResult MissingCaller() =>
        Problem(StatusCodes.Status401Unauthorized, "Authentication is required.", "Provide a valid access token.");

    private ObjectResult Problem(int status, string title, string? detail)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = HttpContext.Request.Path.Value
        };

        return Wrap(problem, status);
    }

    private ObjectResult ValidationProblem(IReadOnlyDictionary<string, string[]> errors)
    {
        var problem = new ValidationProblemDetails(errors.ToDictionary(pair => pair.Key, pair => pair.Value))
        {
            Type = "https://docs.elysium.local/problems/validation",
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Correct the highlighted fields and retry.",
            Instance = HttpContext.Request.Path.Value
        };

        return Wrap(problem, StatusCodes.Status400BadRequest);
    }

    private ObjectResult Wrap(ProblemDetails problem, int status)
    {
        problem.Extensions["correlationId"] = HttpContext.Items[CorrelationIdMiddleware.ItemKey]?.ToString();

        var response = new ObjectResult(problem) { StatusCode = status };
        response.ContentTypes.Add("application/problem+json");
        return response;
    }
}
