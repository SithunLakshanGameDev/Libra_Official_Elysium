namespace Elysium.Identity.Application.Authorization;

public interface ICurrentUser
{
    string? UserId { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string roleName);
}