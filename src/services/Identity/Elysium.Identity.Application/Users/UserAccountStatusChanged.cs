namespace Elysium.Identity.Application.Users;

public sealed record UserAccountStatusChanged(
    string UserId,
    string ChangedByUserId,
    bool PreviousIsActive,
    bool NewIsActive,
    string Reason);
