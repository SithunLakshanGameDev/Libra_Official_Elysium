using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Contracts.Features.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Features.Settings;

[Route("api/v1/user-profiles")]
public sealed class UserProfilesController : SettingsControllerBase
{
    private readonly IUserProfileSettingsService _profiles;

    public UserProfilesController(IUserProfileSettingsService profiles)
    {
        _profiles = profiles;
    }

    [HttpGet("me")]
    [EndpointSummary("Get the signed-in user's profile")]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var result = await _profiles.GetAsync(userId, cancellationToken);
        return ToActionResult(result, view => Ok(ToResponse(view)));
    }

    [HttpPut("me")]
    [EndpointSummary("Update the signed-in user's profile")]
    [EndpointDescription("Updates full name, phone number, contact email and preferred language. The sign-in email cannot be changed here.")]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> UpdateMine(
        [FromBody] UpdateUserProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var command = new UpdateUserProfileCommand(
            request.FullName,
            request.ContactEmail,
            request.PhoneNumber,
            request.PreferredLanguage);

        var result = await _profiles.UpdateAsync(userId, command, cancellationToken);
        return ToActionResult(result, view => Ok(ToResponse(view)));
    }

    private static UserProfileResponse ToResponse(UserProfileView view) =>
        new(
            view.UserId,
            view.FullName,
            view.LoginEmail,
            view.ContactEmail,
            view.PhoneNumber,
            view.PreferredLanguage,
            view.UpdatedAtUtc);
}

[Route("api/v1/user-preferences")]
public sealed class UserPreferencesController : SettingsControllerBase
{
    private readonly IDisplayPreferencesService _preferences;

    public UserPreferencesController(IDisplayPreferencesService preferences)
    {
        _preferences = preferences;
    }

    [HttpGet("me")]
    [EndpointSummary("Get the signed-in user's display preferences")]
    [ProducesResponseType(typeof(DisplayPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var result = await _preferences.GetAsync(userId, cancellationToken);
        return ToActionResult(result, view => Ok(ToResponse(view)));
    }

    [HttpPut("me")]
    [EndpointSummary("Update the signed-in user's display preferences")]
    [ProducesResponseType(typeof(DisplayPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> UpdateMine(
        [FromBody] UpdateDisplayPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var command = new UpdateDisplayPreferencesCommand(request.Theme, request.TimeZone, request.DateFormat);
        var result = await _preferences.UpdateAsync(userId, command, cancellationToken);
        return ToActionResult(result, view => Ok(ToResponse(view)));
    }

    private static DisplayPreferencesResponse ToResponse(DisplayPreferencesView view) =>
        new(view.Theme, view.TimeZone, view.DateFormat, view.UpdatedAtUtc);
}

[Route("api/v1/password-changes")]
public sealed class PasswordChangesController : SettingsControllerBase
{
    private readonly IPasswordChangeService _passwords;

    public PasswordChangesController(IPasswordChangeService passwords)
    {
        _passwords = passwords;
    }

    [HttpPost]
    [EndpointSummary("Change the signed-in user's password")]
    [EndpointDescription("On success every session, including the current one, is signed out.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword);
        var result = await _passwords.ChangeAsync(userId, command, cancellationToken);
        return ToActionResult(result, _ => NoContent());
    }
}

[Route("api/v1/user-sessions")]
public sealed class UserSessionsController : SettingsControllerBase
{
    private readonly IUserSessionService _sessions;

    public UserSessionsController(IUserSessionService sessions)
    {
        _sessions = sessions;
    }

    [HttpGet]
    [EndpointSummary("List the signed-in user's active sessions")]
    [ProducesResponseType(typeof(IReadOnlyList<UserSessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var result = await _sessions.ListAsync(userId, CallerSessionId, cancellationToken);
        return ToActionResult(result, sessions => Ok(sessions
            .Select(session => new UserSessionResponse(
                session.SessionId,
                session.StartedAtUtc,
                session.LastRefreshedAtUtc,
                session.ExpiresAtUtc,
                session.IsCurrent))
            .ToList()));
    }
}

[Route("api/v1/session-revocations")]
public sealed class SessionRevocationsController : SettingsControllerBase
{
    private readonly IUserSessionService _sessions;

    public SessionRevocationsController(IUserSessionService sessions)
    {
        _sessions = sessions;
    }

    [HttpPost]
    [EndpointSummary("Sign out of every session")]
    [EndpointDescription("Revokes all refresh tokens for the signed-in user and rotates the security stamp, so every access token, including the caller's, stops working.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity, "application/problem+json")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        if (CallerId is not { } userId) return MissingCaller();

        var result = await _sessions.RevokeAllAsync(userId, cancellationToken);
        return ToActionResult(result, _ => NoContent());
    }
}
