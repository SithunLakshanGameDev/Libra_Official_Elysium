namespace Elysium.Identity.Contracts.Features.Settings;

public sealed record UpdateUserProfileRequest(
    string? FullName,
    string? ContactEmail,
    string? PhoneNumber,
    string? PreferredLanguage);

public sealed record UserProfileResponse(
    string UserId,
    string FullName,
    string LoginEmail,
    string? ContactEmail,
    string? PhoneNumber,
    string PreferredLanguage,
    DateTimeOffset? UpdatedAtUtc);

public sealed record UpdateDisplayPreferencesRequest(
    string? Theme,
    string? TimeZone,
    string? DateFormat);

public sealed record DisplayPreferencesResponse(
    string Theme,
    string TimeZone,
    string DateFormat,
    DateTimeOffset? UpdatedAtUtc);

public sealed record ChangePasswordRequest(
    string? CurrentPassword,
    string? NewPassword);

public sealed record UserSessionResponse(
    Guid SessionId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset LastRefreshedAtUtc,
    DateTimeOffset ExpiresAtUtc,
    bool IsCurrent);
