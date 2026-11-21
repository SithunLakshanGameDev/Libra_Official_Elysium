namespace Elysium.Intelligence.Api.Recommendations;

internal static class RecommendationProblems
{
    public static IResult FromArgument(HttpContext http, ArgumentException exception)
    {
        var field = string.IsNullOrWhiteSpace(exception.ParamName)
            ? "request"
            : exception.ParamName;
        return Validation(http, field, CleanMessage(exception.Message));
    }

    public static IResult Validation(HttpContext http, string field, string message)
    {
        return Results.Problem(
            title: "One or more validation errors occurred.",
            detail: "Correct the highlighted fields and retry.",
            statusCode: StatusCodes.Status400BadRequest,
            type: "https://docs.elysium.local/problems/validation",
            instance: http.Request.Path.Value,
            extensions: new Dictionary<string, object?>
            {
                ["correlationId"] = CorrelationId(http),
                ["errors"] = new Dictionary<string, string[]>
                {
                    [field] = [message]
                }
            });
    }

    public static IResult NotFound(HttpContext http)
    {
        return Results.Problem(
            title: "Recommendation was not found.",
            detail: "No recommendation exists for the supplied id.",
            statusCode: StatusCodes.Status404NotFound,
            type: "https://docs.elysium.local/problems/not-found",
            instance: http.Request.Path.Value,
            extensions: new Dictionary<string, object?>
            {
                ["correlationId"] = CorrelationId(http)
            });
    }

    private static string CorrelationId(HttpContext http)
    {
        return http.Items["CorrelationId"] as string ?? Guid.NewGuid().ToString();
    }

    private static string CleanMessage(string message)
    {
        const string parameterMarker = " (Parameter '";
        var markerIndex = message.IndexOf(parameterMarker, StringComparison.Ordinal);
        if (markerIndex >= 0)
        {
            message = message[..markerIndex];
        }

        var newlineIndex = message.IndexOf(Environment.NewLine, StringComparison.Ordinal);
        if (newlineIndex >= 0
            && message.Contains("Parameter name:", StringComparison.Ordinal))
        {
            message = message[..newlineIndex];
        }

        return message.Trim();
    }
}
