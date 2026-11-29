namespace Elysium.Identity.Application.Features.Settings;

public interface IUserProfileSettingsService
{
    Task<SettingsResult<UserProfileView>> GetAsync(string userId, CancellationToken cancellationToken = default);

    Task<SettingsResult<UserProfileView>> UpdateAsync(
        string userId,
        UpdateUserProfileCommand command,
        CancellationToken cancellationToken = default);
}

public interface IDisplayPreferencesService
{
    Task<SettingsResult<DisplayPreferencesView>> GetAsync(string userId, CancellationToken cancellationToken = default);

    Task<SettingsResult<DisplayPreferencesView>> UpdateAsync(
        string userId,
        UpdateDisplayPreferencesCommand command,
        CancellationToken cancellationToken = default);
}

public interface IPasswordChangeService
{
    /// <summary>Changes the password and rotates the security stamp, which ends every session.</summary>
    Task<SettingsResult<SettingsUnit>> ChangeAsync(
        string userId,
        ChangePasswordCommand command,
        CancellationToken cancellationToken = default);
}

public interface IUserSessionService
{
    Task<SettingsResult<IReadOnlyList<UserSessionView>>> ListAsync(
        string userId,
        Guid? currentSessionId,
        CancellationToken cancellationToken = default);

    /// <summary>Revokes every refresh-token family for the user and rotates the security stamp.</summary>
    Task<SettingsResult<SettingsUnit>> RevokeAllAsync(string userId, CancellationToken cancellationToken = default);
}
