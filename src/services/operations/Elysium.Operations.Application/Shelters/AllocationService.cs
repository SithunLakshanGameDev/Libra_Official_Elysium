using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Shelters;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Shelters;

/// <summary>
/// Safe allocation (check-in) and release (check-out).
/// Safety comes from: (1) capacity re-checked on the freshly loaded shelter, (2) rowversion on the shelter row so two
/// writers cannot both commit against the same occupancy, (3) retry that reloads and re-validates, (4) a controlled 409 for the loser.
/// </summary>
public class AllocationService(IOperationsDbContext db, ICurrentUser user) : IAllocationService
{
    private const int MaxAttempts = 5;

    public async Task<AllocationResult> AllocateAsync(Guid shelterId, AllocateRequest r, CancellationToken ct = default)
    {
        await ShelterAuth.EnsureActiveAssignmentAsync(db, user, shelterId, ct);
        var actor = user.UserId ?? Guid.Empty;

        if (r.AssistanceRequestId is { } requestId &&
            await db.ShelterAllocations.AnyAsync(a => a.AssistanceRequestId == requestId && a.Status == AllocationStatus.Active, ct))
            throw new ConflictException("This assistance request already has an active shelter allocation.");

        for (var attempt = 1; ; attempt++)
        {
            var shelter = await db.Shelters.FirstOrDefaultAsync(s => s.Id == shelterId, ct)
                          ?? throw new NotFoundException($"Shelter {shelterId} not found.");

            try { shelter.CheckIn(r.People); }
            catch (CapacityExceededException)
            {
                throw new ConflictException(
                    $"Not enough space: {shelter.AvailableSpaces} place(s) left, {r.People} requested.");
            }

            var allocation = new ShelterAllocation(shelterId, r.People, r.AssistanceRequestId, actor);
            db.ShelterAllocations.Add(allocation);
            db.ShelterChangeLogs.Add(new ShelterChangeLog(shelterId, ShelterChangeType.CheckIn,
                $"Allocated {r.People} (allocation {allocation.Id}). Occupancy {shelter.Occupancy}/{shelter.Capacity}.", actor));

            try
            {
                await db.SaveChangesAsync(ct);
                return ToResult(allocation, shelter);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts) { db.ChangeTracker.Clear(); }
            catch (DbUpdateConcurrencyException)
            { throw new ConflictException("The shelter is being updated by other requests. Please retry."); }
            catch (DbUpdateException)
            { throw new ConflictException("This allocation conflicts with an existing active allocation."); }
        }
    }

    public async Task<AllocationResult> CheckOutAsync(Guid shelterId, Guid allocationId, CancellationToken ct = default)
    {
        await ShelterAuth.EnsureActiveAssignmentAsync(db, user, shelterId, ct);
        var actor = user.UserId ?? Guid.Empty;

        for (var attempt = 1; ; attempt++)
        {
            var allocation = await db.ShelterAllocations
                                 .FirstOrDefaultAsync(a => a.Id == allocationId && a.ShelterId == shelterId, ct)
                             ?? throw new NotFoundException($"Allocation {allocationId} not found in shelter {shelterId}.");
            if (allocation.Status != AllocationStatus.Active)
                throw new ConflictException("This allocation has already been released.");

            var shelter = await db.Shelters.FirstOrDefaultAsync(s => s.Id == shelterId, ct)
                          ?? throw new NotFoundException($"Shelter {shelterId} not found.");

            allocation.Release(actor);
            shelter.CheckOut(allocation.People);
            db.ShelterChangeLogs.Add(new ShelterChangeLog(shelterId, ShelterChangeType.CheckOut,
                $"Released allocation {allocation.Id} ({allocation.People}). Occupancy {shelter.Occupancy}/{shelter.Capacity}.", actor));

            try
            {
                await db.SaveChangesAsync(ct);
                return ToResult(allocation, shelter);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts) { db.ChangeTracker.Clear(); }
            catch (DbUpdateConcurrencyException)
            { throw new ConflictException("The shelter is being updated by other requests. Please retry."); }
        }
    }

    public async Task<PagedResult<AllocationDto>> GetHistoryAsync(Guid shelterId, AllocationHistoryQuery query, CancellationToken ct = default)
    {
        await ShelterAuth.EnsureCanReviewShelterHistoryAsync(db, user, shelterId, ct);
        if (!await db.Shelters.AnyAsync(s => s.Id == shelterId, ct))
            throw new NotFoundException($"Shelter {shelterId} not found.");

        var q = db.ShelterAllocations.AsNoTracking().Where(a => a.ShelterId == shelterId);
        if (query.Status is { } status) q = q.Where(a => a.Status == status);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(a => a.AllocatedAtUtc)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new PagedResult<AllocationDto>(items.Select(ToDto).ToList(), query.Page, query.PageSize, total);
    }

    private static AllocationResult ToResult(ShelterAllocation a, Shelter s) =>
        new(ToDto(a), s.Occupancy, s.Capacity, s.AvailableSpaces);

    private static AllocationDto ToDto(ShelterAllocation a) => new(
        a.Id, a.ShelterId, a.People, a.AssistanceRequestId, a.Status.ToString(),
        a.AllocatedByUserId, a.AllocatedAtUtc, a.ReleasedByUserId, a.ReleasedAtUtc);
}
