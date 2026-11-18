namespace Elysium.Identity.Application.Users;

public interface IAccountStatusService
{
    Task<ChangeAccountStatusResult> ChangeStatusAsync(
        string userId,
        bool isActive,
        string reason,
        Guid correlationId,
        CancellationToken cancellationToken = default);
}