using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Persistence.Outbox;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Users;

public sealed class AccountStatusService : IAccountStatusService
{
    private readonly IdentityDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUser _currentUser;

    public AccountStatusService(
        IdentityDbContext db,
        UserManager<ApplicationUser> userManager,
        ICurrentUser currentUser)
    {
        _db = db;
        _userManager = userManager;
        _currentUser = currentUser;
    }

    public async Task<ChangeAccountStatusResult> ChangeStatusAsync(
        string userId,
        bool isActive,
        string reason,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        var actorId = _currentUser.UserId;

        if (!_currentUser.IsAuthenticated ||
            string.IsNullOrWhiteSpace(actorId))
        {
            return ChangeAccountStatusResult.Unauthenticated;
        }

        if (!_currentUser.IsInRole(IdentityRoles.SystemAdministrator))
        {
            return ChangeAccountStatusResult.Forbidden;
        }

        // Re-check the administrator's current database permissions.
        var administrator = await _userManager.FindByIdAsync(actorId);

        if (administrator is null ||
            !administrator.IsActive ||
            !await _userManager.IsInRoleAsync(
                administrator, IdentityRoles.SystemAdministrator))
        {
            return ChangeAccountStatusResult.Forbidden;
        }

        var cleanReason = reason?.Trim();

        if (string.IsNullOrWhiteSpace(cleanReason) ||
            cleanReason.Length < 3 ||
            cleanReason.Length > 500)
        {
            return ChangeAccountStatusResult.InvalidReason;
        }

        if (correlationId == Guid.Empty)
        {
            throw new ArgumentException(
                "A correlation ID is required.",
                nameof(correlationId));
        }

        if (actorId == userId && !isActive)
        {
            return ChangeAccountStatusResult.SelfDeactivationNotAllowed;
        }

        var user = await _db.Users.SingleOrDefaultAsync(
            account => account.Id == userId,
            cancellationToken);

        if (user is null)
        {
            return ChangeAccountStatusResult.NotFound;
        }

        if (user.IsActive == isActive)
        {
            return ChangeAccountStatusResult.Unchanged;
        }

        var auditEvent = new UserAccountStatusChanged(
            user.Id,
            actorId,
            user.IsActive,
            isActive,
            cleanReason);

        user.IsActive = isActive;
        user.ConcurrencyStamp = Guid.NewGuid().ToString();
        user.SecurityStamp = Guid.NewGuid().ToString();

        var message = new OutboxMessage
        {
            MessageId = Guid.NewGuid(),
            EventType = nameof(UserAccountStatusChanged),
            EventVersion = 1,
            OccurredAtUtc = DateTimeOffset.UtcNow,
            CorrelationId = correlationId,
            Producer = "IdentityService",
            Payload = JsonSerializer.Serialize(
                auditEvent,
                new JsonSerializerOptions(JsonSerializerDefaults.Web))
        };

        _db.OutboxMessages.Add(message);

        try
        {
            // EF saves both changes in one database transaction.
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Discard this operation's pending changes after rollback.
            _db.Entry(user).State = EntityState.Detached;
            _db.Entry(message).State = EntityState.Detached;

            return ChangeAccountStatusResult.Conflict;
        }

        return ChangeAccountStatusResult.Updated;
    }
}