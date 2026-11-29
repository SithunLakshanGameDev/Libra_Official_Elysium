using Elysium.Operations.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Security;

public static class ShelterAuth
{
    public static async Task EnsureActiveAssignmentAsync(
        IOperationsDbContext db, ICurrentUser user, Guid shelterId, CancellationToken ct = default)
    {
        user.EnsureShelterOperationalRole();
        if (user.IsInAnyRole(Roles.SystemAdministrator))
            return;

        var userId = user.UserId
                     ?? throw new ForbiddenException("User id is required for shelter administrator operations.");

        var assigned = await db.ShelterAdministratorAssignments.AsNoTracking()
            .AnyAsync(a => a.ShelterId == shelterId && a.UserId == userId && a.RemovedAtUtc == null, ct);
        if (!assigned)
            throw new ForbiddenException("You are not assigned as administrator for this shelter.");
    }

    /// <summary>Emergency coordinators and system administrators may review any shelter; shelter admins only assigned shelters.</summary>
    public static async Task EnsureCanReviewShelterHistoryAsync(
        IOperationsDbContext db, ICurrentUser user, Guid shelterId, CancellationToken ct = default)
    {
        user.EnsureCanReviewShelterHistory();
        if (user.IsInAnyRole(Roles.EmergencyCoordinator, Roles.SystemAdministrator))
            return;
        await EnsureActiveAssignmentAsync(db, user, shelterId, ct);
    }
}