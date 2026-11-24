namespace Elysium.Identity.Application.Authentication;

public interface IAuthenticationService
{
    Task<string?> GetDisplayNameAsync(string userId, CancellationToken cancellationToken);

    Task<AuthenticationTokens?> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task<AuthenticationTokens?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}