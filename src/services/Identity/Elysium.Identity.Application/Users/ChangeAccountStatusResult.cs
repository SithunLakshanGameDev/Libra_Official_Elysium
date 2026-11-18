namespace Elysium.Identity.Application.Users;

public enum ChangeAccountStatusResult
{
    Updated,
    Unchanged,
    NotFound,
    Unauthenticated,
    Forbidden,
    InvalidReason,
    SelfDeactivationNotAllowed,
    Conflict
}