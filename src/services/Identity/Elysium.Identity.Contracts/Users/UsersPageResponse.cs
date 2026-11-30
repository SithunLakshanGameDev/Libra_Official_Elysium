namespace Elysium.Identity.Contracts.Users;

public sealed class UserListItemResponse
{
    public string UserId { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string? Email { get; init; }
}

public sealed class UsersPageResponse
{
    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int Total { get; init; }

    public IReadOnlyList<UserListItemResponse> Items { get; init; } =
        Array.Empty<UserListItemResponse>();
}