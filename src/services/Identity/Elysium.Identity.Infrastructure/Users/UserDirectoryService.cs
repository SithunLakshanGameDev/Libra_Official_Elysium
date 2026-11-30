using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Organisations;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Users;

public sealed class UserDirectoryService : IUserDirectoryService
{
    private readonly IdentityDbContext _db;
    private readonly ICurrentUser _currentUser;

    public UserDirectoryService(IdentityDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<(ListUsersByRoleResult Result, Page<UserDirectoryItem>? Page)> ListByRoleAsync(
        string? role,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated ||
            string.IsNullOrWhiteSpace(_currentUser.UserId))
        {
            return (ListUsersByRoleResult.Unauthenticated, null);
        }

        if (!_currentUser.IsInRole(IdentityRoles.SystemAdministrator) &&
            !_currentUser.IsInRole(IdentityRoles.EmergencyCoordinator))
        {
            return (ListUsersByRoleResult.Forbidden, null);
        }

        if (!await _db.Users.AnyAsync(
                user => user.Id == _currentUser.UserId && user.IsActive,
                cancellationToken))
        {
            return (ListUsersByRoleResult.Forbidden, null);
        }

        var roleName = role?.Trim();

        if (string.IsNullOrWhiteSpace(roleName) ||
            !IdentityRoles.All.Contains(roleName, StringComparer.Ordinal))
        {
            return (ListUsersByRoleResult.InvalidRole, null);
        }

        if (page < 1 || pageSize is < 1 or > 100)
        {
            return (ListUsersByRoleResult.InvalidPaging, null);
        }

        var query =
            from user in _db.Users.AsNoTracking()
            join userRole in _db.UserRoles on user.Id equals userRole.UserId
            join identityRole in _db.Roles on userRole.RoleId equals identityRole.Id
            where user.IsActive && identityRole.Name == roleName
            select user;

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(user => user.FullName)
            .ThenBy(user => user.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserDirectoryItem(
                user.Id,
                user.FullName,
                user.Email))
            .ToListAsync(cancellationToken);

        return (ListUsersByRoleResult.Success, new Page<UserDirectoryItem>(page, pageSize, total, items));
    }
}