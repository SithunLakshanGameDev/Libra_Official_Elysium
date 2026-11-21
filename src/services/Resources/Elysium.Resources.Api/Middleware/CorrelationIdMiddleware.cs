namespace Elysium.Resources.Api.Middleware;

public sealed class CorrelationIdMiddleware : IMiddleware
{
  public const string HeaderName = "X-Correlation-ID";
  public const string ItemKey = "CorrelationId";

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var header)
            && Guid.TryParse(header.ToString(), out var parsed)
            ? parsed
            : Guid.NewGuid();

        context.Items[ItemKey] = correlationId;
        context.Response.Headers[HeaderName] = correlationId.ToString();

        await next(context);
    }
}