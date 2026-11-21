using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Persistence.Outbox;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Users;

public sealed class UserRoleService : IUserRoleService
{
    private readonly IdentityDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUser _currentUser;

    public UserRoleService(
        IdentityDbContext db,
        UserManager<ApplicationUser> userManager,
        ICurrentUser currentUser)
    {
        _db = db;
        _userManager = userManager;
        _currentUser = currentUser;
    }

    public async Task<ChangeUserRoleResult> ChangeRoleAsync(
        string userId,
        string roleName,
        bool assign,
        string reason,
        Guid correlationId,
        CancellationToken cancellationToken = default)
    {
        var actorId = _currentUser.UserId;

        if (!_currentUser.IsAuthenticated ||
            string.IsNullOrWhiteSpace(actorId))
        {
            return ChangeUserRoleResult.Unauthenticated;
        }

        if (!_currentUser.IsInRole(IdentityRoles.SystemAdministrator))
        {
            return ChangeUserRoleResult.Forbidden;
        }

        var administrator = await _userManager.FindByIdAsync(actorId);

        if (administrator is null ||
            !administrator.IsActive ||
            !await _userManager.IsInRoleAsync(
                administrator, IdentityRoles.SystemAdministrator))
        {
            return ChangeUserRoleResult.Forbidden;
        }

        var cleanRole = roleName?.Trim();

        if (string.IsNullOrWhiteSpace(cleanRole) ||
            !IdentityRoles.All.Contains(cleanRole))
        {
            return ChangeUserRoleResult.InvalidRole;
        }

        var cleanReason = reason?.Trim();

        if (string.IsNullOrWhiteSpace(cleanReason) ||
            cleanReason.Length < 3 ||
            cleanReason.Length > 500)
        {
            return ChangeUserRoleResult.InvalidReason;
        }

        if (correlationId == Guid.Empty)
        {
            throw new ArgumentException(
                "A correlation ID is required.",
                nameof(correlationId));
        }

        if (actorId == userId &&
            cleanRole == IdentityRoles.SystemAdministrator &&
            !assign)
        {
            return ChangeUserRoleResult.SelfAdministratorRemovalNotAllowed;
        }

        var user = await _db.Users.SingleOrDefaultAsync(
            account => account.Id == userId,
            cancellationToken);

        if (user is null)
        {
            return ChangeUserRoleResult.NotFound;
        }

        var role = await _db.Roles.SingleOrDefaultAsync(
            item => item.Name == cleanRole,
            cancellationToken);

        if (role is null)
        {
            return ChangeUserRoleResult.InvalidRole;
        }

        var membership = await _db.UserRoles.SingleOrDefaultAsync(
            item => item.UserId == userId && item.RoleId == role.Id,
            cancellationToken);

        if ((assign && membership is not null) ||
            (!assign && membership is null))
        {
            return ChangeUserRoleResult.Unchanged;
        }

        if (assign)
        {
            membership = new IdentityUserRole<string>
            {
                UserId = userId,
                RoleId = role.Id
            };

            _db.UserRoles.Add(membership);
        }
        else
        {
            _db.UserRoles.Remove(membership!);
        }

        user.ConcurrencyStamp = Guid.NewGuid().ToString();
        user.SecurityStamp = Guid.NewGuid().ToString();

        var auditEvent = new UserRoleChanged(
            userId,
            actorId,
            cleanRole,
            assign,
            cleanReason);

        var message = new OutboxMessage
        {
            MessageId = Guid.NewGuid(),
            EventType = nameof(UserRoleChanged),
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
            // Save the role change, user stamps and audit message together.
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            _db.Entry(user).State = EntityState.Detached;
            _db.Entry(membership!).State = EntityState.Detached;
            _db.Entry(message).State = EntityState.Detached;

            return ChangeUserRoleResult.Conflict;
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            // Concurrent assignment can hit the unique user/role key before the user-stamp check.
            // SaveChanges has rolled back the role change and its audit record together.
            _db.ChangeTracker.Clear();
            return ChangeUserRoleResult.Conflict;
        }

        return ChangeUserRoleResult.Updated;
    }
}
