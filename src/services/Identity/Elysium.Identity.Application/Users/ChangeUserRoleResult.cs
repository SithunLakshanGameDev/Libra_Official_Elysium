namespace Elysium.Identity.Application.Users;

public enum ChangeUserRoleResult
{
    Updated,
    Unchanged,
    NotFound,
    Unauthenticated,
    Forbidden,
    InvalidRole,
    InvalidReason,
    SelfAdministratorRemovalNotAllowed,
    Conflict
}