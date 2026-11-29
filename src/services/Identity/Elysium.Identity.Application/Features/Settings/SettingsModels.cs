namespace Elysium.Identity.Application.Features.Settings;

public sealed record UpdateUserProfileCommand(
    string? FullName,
    string? ContactEmail,
    string? PhoneNumber,
    string? PreferredLanguage);

public sealed record UpdateDisplayPreferencesCommand(
    string? Theme,
    string? TimeZone,
    string? DateFormat);

public sealed record ChangePasswordCommand(
    string? CurrentPassword,
    string? NewPassword);

public sealed record UserProfileView(
    string UserId,
    string FullName,
    string LoginEmail,
    string? ContactEmail,
    string? PhoneNumber,
    string PreferredLanguage,
    DateTimeOffset? UpdatedAtUtc);

public sealed record DisplayPreferencesView(
    string Theme,
    string TimeZone,
    string DateFormat,
    DateTimeOffset? UpdatedAtUtc);

public sealed record UserSessionView(
    Guid SessionId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset LastRefreshedAtUtc,
    DateTimeOffset ExpiresAtUtc,
    bool IsCurrent);
