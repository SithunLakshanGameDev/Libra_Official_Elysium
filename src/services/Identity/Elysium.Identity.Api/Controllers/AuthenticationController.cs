using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Contracts.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoginService =
    Elysium.Identity.Application.Authentication.IAuthenticationService;

namespace Elysium.Identity.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthenticationController : ControllerBase
{
    private readonly LoginService _authenticationService;

    public AuthenticationController(LoginService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        // Responses containing tokens must not be cached.
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        var tokens = await _authenticationService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (tokens is null)
        {
            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Login failed.",
                Detail = "The credentials are invalid or login is unavailable.",
                Instance = HttpContext.Request.Path.Value
            };

            problem.Extensions["correlationId"] =
                HttpContext.Items[
                    CorrelationIdMiddleware.ItemKey]?.ToString();

            Response.Headers.WWWAuthenticate = "Bearer";

            var response = new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };

            response.ContentTypes.Add("application/problem+json");
            return response;
        }

        return Ok(new LoginResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAtUtc,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAtUtc));
    }
}