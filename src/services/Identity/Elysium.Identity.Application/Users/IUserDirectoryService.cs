using Elysium.Identity.Application.Organisations;

namespace Elysium.Identity.Application.Users;

public sealed record UserDirectoryItem(string UserId, string FullName, string? Email);

public enum ListUsersByRoleResult
{
    Success,
    Unauthenticated,
    Forbidden,
    InvalidRole,
    InvalidPaging
}

public interface IUserDirectoryService
{
    Task<(ListUsersByRoleResult Result, Page<UserDirectoryItem>? Page)> ListByRoleAsync(
        string? role,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}