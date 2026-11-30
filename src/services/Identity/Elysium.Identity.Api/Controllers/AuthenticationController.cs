using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Contracts.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        var result = await _authenticationService.RegisterCitizenAsync(
            request.FullName,
            request.Email,
            request.Password,
            cancellationToken);

        if (result.Tokens is null)
        {
            var problem = new ProblemDetails
            {
                Status = result.Conflict
                    ? StatusCodes.Status409Conflict
                    : StatusCodes.Status400BadRequest,
                Title = "Registration failed.",
                Detail = result.Error ?? "Registration is unavailable.",
                Instance = HttpContext.Request.Path.Value
            };
            problem.Extensions["correlationId"] =
                HttpContext.Items[CorrelationIdMiddleware.ItemKey]?.ToString();
            return new ObjectResult(problem)
            {
                StatusCode = problem.Status,
                ContentTypes = { "application/problem+json" }
            };
        }

        return Ok(new LoginResponse(
            result.Tokens.AccessToken,
            result.Tokens.AccessTokenExpiresAtUtc,
            result.Tokens.RefreshToken,
            result.Tokens.RefreshTokenExpiresAtUtc));
    }

    [AllowAnonymous]
    [HttpPost("accept-invitation")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AcceptInvitation(
        [FromBody] AcceptInvitationRequest request,
        CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";

        var result = await _authenticationService.AcceptInvitationAsync(
            request.InvitationToken,
            request.Password,
            request.FullName,
            cancellationToken);

        if (result.Tokens is null)
        {
            var problem = new ProblemDetails
            {
                Status = result.Status,
                Title = "Invitation could not be accepted.",
                Detail = result.Error ?? "The invitation is invalid or has expired.",
                Instance = HttpContext.Request.Path.Value
            };
            problem.Extensions["correlationId"] =
                HttpContext.Items[CorrelationIdMiddleware.ItemKey]?.ToString();
            return new ObjectResult(problem)
            {
                StatusCode = result.Status,
                ContentTypes = { "application/problem+json" }
            };
        }

        return Ok(new LoginResponse(
            result.Tokens.AccessToken,
            result.Tokens.AccessTokenExpiresAtUtc,
            result.Tokens.RefreshToken,
            result.Tokens.RefreshTokenExpiresAtUtc));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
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