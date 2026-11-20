namespace Elysium.Identity.Application.Users;

public interface IUserRoleService
{
    Task<ChangeUserRoleResult> ChangeRoleAsync(
        string userId,
        string roleName,
        bool assign,
        string reason,
        Guid correlationId,
        CancellationToken cancellationToken = default);
}