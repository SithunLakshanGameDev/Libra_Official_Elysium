namespace Elysium.Identity.Application.Authentication;

public interface IAuthenticationService
{
    Task<AuthenticationTokens?> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}