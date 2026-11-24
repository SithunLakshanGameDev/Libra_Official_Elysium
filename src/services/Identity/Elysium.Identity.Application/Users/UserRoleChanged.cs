namespace Elysium.Identity.Application.Users;

public sealed record UserRoleChanged(
    string UserId,
    string ChangedByUserId,
    string RoleName,
    bool Assigned,
    string Reason);