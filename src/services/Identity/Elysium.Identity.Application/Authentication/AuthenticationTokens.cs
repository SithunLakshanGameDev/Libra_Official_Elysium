namespace Elysium.Identity.Application.Authentication;

public sealed record AuthenticationTokens(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc);