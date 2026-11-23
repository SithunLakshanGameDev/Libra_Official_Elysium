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

    [Authorize]
    [HttpGet("session")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(SessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Session(CancellationToken cancellationToken)
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var name = await _authenticationService.GetDisplayNameAsync(userId, cancellationToken);
        if (name is null) return Challenge();

        var roles = User.FindAll("role").Select(claim => claim.Value).ToArray();
        return Ok(new SessionResponse(userId, name, roles));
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
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        var tokens = await _authenticationService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (tokens is null)
        {
            return AuthenticationError(
                "Login failed.",
                "The credentials are invalid or login is unavailable.");
        }

        return Ok(new LoginResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAtUtc,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAtUtc));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        var tokens = await _authenticationService.RefreshAsync(
            request.RefreshToken,
            cancellationToken);

        if (tokens is null)
        {
            return AuthenticationError(
                "Token refresh failed.",
                "The refresh token is invalid or the session has ended.");
        }

        return Ok(new LoginResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAtUtc,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAtUtc));
    }

    /// <summary>End the session represented by this refresh token. Repeated logout is harmless.</summary>
    [AllowAnonymous]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";
        await _authenticationService.LogoutAsync(request.RefreshToken, cancellationToken);
        return NoContent();
    }

    private ObjectResult AuthenticationError(string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = title,
            Detail = detail,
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
}