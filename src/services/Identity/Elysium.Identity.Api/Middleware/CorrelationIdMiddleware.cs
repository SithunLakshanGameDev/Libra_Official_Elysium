namespace Elysium.Identity.Api.Middleware;

public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-ID";
    public const string ItemKey = "CorrelationId";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var suppliedId = context.Request.Headers[HeaderName].ToString();

        var correlationId =
            Guid.TryParse(suppliedId, out var parsedId) &&
            parsedId != Guid.Empty
                ? parsedId
                : Guid.NewGuid();

        context.Items[ItemKey] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] =
                correlationId.ToString();

            return Task.CompletedTask;
        });

        await _next(context);
    }
}