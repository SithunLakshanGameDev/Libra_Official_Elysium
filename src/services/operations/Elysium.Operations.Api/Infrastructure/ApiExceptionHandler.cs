using Elysium.Operations.Application.Common;
using Elysium.Operations.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Infrastructure;

/// <summary>Maps business/application exceptions to consistent ProblemDetails responses.</summary>
public class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            CapacityExceededException => (StatusCodes.Status409Conflict, "Capacity exceeded"),
            InvalidStateException => (StatusCodes.Status409Conflict, "Invalid state transition"),
            DomainException => (StatusCodes.Status400BadRequest, "Business rule violated"),
            NotFoundException => (StatusCodes.Status404NotFound, "Not found"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (0, string.Empty)
        };
        if (status == 0) return false; // unhandled -> default 500 handling

        ctx.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = ex.Message }
        });
    }
}
