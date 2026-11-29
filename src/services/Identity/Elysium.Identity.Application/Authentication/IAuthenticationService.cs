namespace Elysium.Identity.Application.Authentication;

public sealed record RegistrationResult(
    AuthenticationTokens? Tokens,
    string? Error,
    bool Conflict);

public sealed record InvitationCreateResult(
    string? InvitationToken,
    string? Email,
    string? RoleName,
    DateTimeOffset? ExpiresAtUtc,
    int Status,
    string? Error);

public sealed record InvitationAcceptResult(
    AuthenticationTokens? Tokens,
    int Status,
    string? Error);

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

    Task<RegistrationResult> RegisterCitizenAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<InvitationCreateResult> CreateStaffInvitationAsync(
        string email,
        string fullName,
        string roleName,
        string invitedByUserId,
        string reason,
        CancellationToken cancellationToken = default);

    Task<InvitationAcceptResult> AcceptInvitationAsync(
        string invitationToken,
        string password,
        string? fullName,
        CancellationToken cancellationToken = default);
}
