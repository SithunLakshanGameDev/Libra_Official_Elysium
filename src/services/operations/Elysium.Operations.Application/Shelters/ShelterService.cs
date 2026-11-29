using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Domain.Shelters;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Shelters;

public class ShelterService(IOperationsDbContext db, ICurrentUser user) : IShelterService
{
    private const int MaxAttempts = 3;

    // ---------- Commands ----------

    public async Task<ShelterDto> CreateAsync(CreateShelterRequest r, CancellationToken ct = default)
    {
        user.EnsureCanManageShelterCatalog();

        var shelter = new Shelter(r.Name, r.Address ?? string.Empty, r.Latitude, r.Longitude, r.Capacity, r.CrisisEventId,
            r.Type, r.ContactPhone, r.ContactEmail, r.AccessibilityNotes);
        foreach (var f in r.Facilities ?? [])
            shelter.AddFacility(new ShelterFacility(shelter.Id, f.Type, f.Notes, f.IsAccessible));

        db.Shelters.Add(shelter);
        db.ShelterChangeLogs.Add(Log(shelter.Id, ShelterChangeType.Created,
            $"Created '{shelter.Name}' with capacity {shelter.Capacity}."));
        await db.SaveChangesAsync(ct);
        return ToDto(shelter);
    }

    public Task<ShelterDto> UpdateDetailsAsync(Guid id, UpdateShelterRequest r, CancellationToken ct = default) =>
        MutateCatalogAsync(id, ShelterChangeType.DetailsUpdated, s =>
        {
            s.UpdateCatalog(r.Name, r.Address ?? string.Empty, r.Latitude, r.Longitude,
                r.Type, r.ContactPhone, r.ContactEmail, r.AccessibilityNotes);
            return $"Catalog updated: '{s.Name}', '{s.Address}'.";
        }, ct);

    public Task<ShelterDto> ChangeCapacityAsync(Guid id, int capacity, CancellationToken ct = default) =>
        MutateCatalogAsync(id, ShelterChangeType.CapacityChanged, s =>
        {
            var old = s.Capacity;
            s.ChangeCapacity(capacity);
            return $"Capacity changed {old} -> {s.Capacity}.";
        }, ct);

    public Task<ShelterDto> OpenAsync(Guid id, CancellationToken ct = default) =>
        MutateOperationalAsync(id, ShelterChangeType.Opened, s => { s.Open(); return $"Shelter opened (status {s.Status})."; }, ct);

    public Task<ShelterDto> CloseAsync(Guid id, CancellationToken ct = default) =>
        MutateOperationalAsync(id, ShelterChangeType.Closed, s => { s.Close(); return "Shelter closed."; }, ct);

    public Task<ShelterDto> CheckInAsync(Guid id, int people, CancellationToken ct = default) =>
        MutateOperationalAsync(id, ShelterChangeType.CheckIn, s =>
        {
            s.CheckIn(people);
            return $"Checked in {people}. Occupancy {s.Occupancy}/{s.Capacity}.";
        }, ct);

    public Task<ShelterDto> CheckOutAsync(Guid id, int people, CancellationToken ct = default) =>
        MutateOperationalAsync(id, ShelterChangeType.CheckOut, s =>
        {
            s.CheckOut(people);
            return $"Checked out {people}. Occupancy {s.Occupancy}/{s.Capacity}.";
        }, ct);

    public Task<ShelterDto> AddFacilityAsync(Guid id, FacilityRequest r, CancellationToken ct = default) =>
        MutateCatalogAsync(id, ShelterChangeType.FacilityAdded, s =>
        {
            s.AddFacility(new ShelterFacility(s.Id, r.Type, r.Notes, r.IsAccessible));
            return $"Facility added: {r.Type} (accessible: {r.IsAccessible}).";
        }, ct);

    public Task<ShelterDto> RemoveFacilityAsync(Guid id, Guid facilityId, CancellationToken ct = default) =>
        MutateCatalogAsync(id, ShelterChangeType.FacilityRemoved, s =>
        {
            var removed = s.RemoveFacility(facilityId)
                          ?? throw new NotFoundException($"Facility {facilityId} not found on shelter {id}.");
            return $"Facility removed: {removed.Type}.";
        }, ct);

    public async Task<ShelterAdministratorDto> AssignAdministratorAsync(Guid shelterId, Guid assigneeUserId, CancellationToken ct = default)
    {
        user.EnsureCanManageShelterAdministrators();
        if (!await db.Shelters.AnyAsync(s => s.Id == shelterId, ct))
            throw new NotFoundException($"Shelter {shelterId} not found.");

        var hasActive = await db.ShelterAdministratorAssignments
            .AnyAsync(a => a.ShelterId == shelterId && a.UserId == assigneeUserId && a.RemovedAtUtc == null, ct);
        if (hasActive)
            throw new ConflictException("This user is already an active administrator for this shelter.");

        var actor = user.UserId ?? Guid.Empty;
        var assignment = new ShelterAdministratorAssignment(shelterId, assigneeUserId, actor);
        db.ShelterAdministratorAssignments.Add(assignment);
        db.ShelterChangeLogs.Add(Log(shelterId, ShelterChangeType.AdministratorAssigned,
            $"Assigned shelter administrator user {assigneeUserId}."));
        await db.SaveChangesAsync(ct);
        return ToAdminDto(assignment);
    }

    public async Task<ShelterAdministratorDto> RemoveAdministratorAsync(Guid shelterId, Guid assigneeUserId, CancellationToken ct = default)
    {
        user.EnsureCanManageShelterAdministrators();
        var assignment = await db.ShelterAdministratorAssignments
                             .FirstOrDefaultAsync(a => a.ShelterId == shelterId && a.UserId == assigneeUserId && a.RemovedAtUtc == null, ct)
                         ?? throw new NotFoundException("No active administrator assignment found for this user and shelter.");

        assignment.Remove();
        db.ShelterChangeLogs.Add(Log(shelterId, ShelterChangeType.AdministratorRemoved,
            $"Removed shelter administrator user {assigneeUserId}."));
        await db.SaveChangesAsync(ct);
        return ToAdminDto(assignment);
    }

    // ---------- Queries ----------

    public async Task<ShelterDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var shelter = await db.Shelters.AsNoTracking().Include(s => s.Facilities)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException($"Shelter {id} not found.");
        return ToDto(shelter);
    }

    public async Task<PagedResult<PublicShelterDto>> ListPublicAsync(PublicShelterQuery query, CancellationToken ct = default)
    {
        var q = db.Shelters.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var t = query.Search.Trim();
            q = q.Where(s => s.Name.Contains(t) || s.Address.Contains(t));
        }
        if (query.Status is { } status) q = q.Where(s => s.Status == status);
        if (query.OnlyWithAvailability)
            q = q.Where(s => s.Status == ShelterStatus.Open && s.Capacity - s.Occupancy > 0);

        var total = await q.CountAsync(ct);
        var page = await q.OrderBy(s => s.Name)
            .Include(s => s.Facilities)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<PublicShelterDto>(page.Select(ToPublicDto).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<PagedResult<ShelterDto>> SearchAsync(ShelterQuery query, CancellationToken ct = default)
    {
        var q = db.Shelters.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var t = query.Search.Trim();
            q = q.Where(s => s.Name.Contains(t) || s.Address.Contains(t));
        }
        if (query.Status is { } status) q = q.Where(s => s.Status == status);
        if (query.CrisisEventId is { } crisis) q = q.Where(s => s.CrisisEventId == crisis);

        var minSpaces = query.MinAvailableSpaces ?? 0;
        if (query.OnlyWithAvailability)
        {
            minSpaces = Math.Max(minSpaces, 1);
            q = q.Where(s => s.Status == ShelterStatus.Open);
        }
        if (minSpaces > 0) q = q.Where(s => s.Capacity - s.Occupancy >= minSpaces);

        if (query.FacilityType is { } ft) q = q.Where(s => s.Facilities.Any(f => f.Type == ft));
        if (query.AccessibleOnly) q = q.Where(s => s.Facilities.Any(f => f.IsAccessible));

        q = string.Equals(query.SortBy, "availability", StringComparison.OrdinalIgnoreCase)
            ? q.OrderByDescending(s => s.Capacity - s.Occupancy).ThenBy(s => s.Name)
            : q.OrderBy(s => s.Name);

        var total = await q.CountAsync(ct);
        var page = await q.Include(s => s.Facilities)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ShelterDto>(page.Select(ToDto).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<PagedResult<ShelterDto>> ListMineAsync(ShelterQuery query, CancellationToken ct = default)
    {
        user.EnsureShelterOperationalRole();
        var userId = user.UserId
                     ?? throw new ForbiddenException("User id is required.");

        if (user.IsInAnyRole(Roles.SystemAdministrator))
            return await SearchAsync(query, ct);

        var assignedShelterIds = db.ShelterAdministratorAssignments.AsNoTracking()
            .Where(a => a.UserId == userId && a.RemovedAtUtc == null)
            .Select(a => a.ShelterId);

        var q = db.Shelters.AsNoTracking().Where(s => assignedShelterIds.Contains(s.Id));

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var t = query.Search.Trim();
            q = q.Where(s => s.Name.Contains(t) || s.Address.Contains(t));
        }
        if (query.Status is { } status) q = q.Where(s => s.Status == status);

        var total = await q.CountAsync(ct);
        var page = await q.OrderBy(s => s.Name).Include(s => s.Facilities)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ShelterDto>(page.Select(ToDto).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<IReadOnlyList<ShelterAdministratorDto>> ListAdministratorsAsync(Guid shelterId, CancellationToken ct = default)
    {
        if (!await db.Shelters.AnyAsync(s => s.Id == shelterId, ct))
            throw new NotFoundException($"Shelter {shelterId} not found.");

        var rows = await db.ShelterAdministratorAssignments.AsNoTracking()
            .Where(a => a.ShelterId == shelterId)
            .OrderByDescending(a => a.AssignedAtUtc)
            .ToListAsync(ct);
        return rows.Select(ToAdminDto).ToList();
    }

    public async Task<IReadOnlyList<ShelterChangeDto>> GetHistoryAsync(Guid id, CancellationToken ct = default)
    {
        await ShelterAuth.EnsureCanReviewShelterHistoryAsync(db, user, id, ct);
        if (!await db.Shelters.AnyAsync(s => s.Id == id, ct))
            throw new NotFoundException($"Shelter {id} not found.");

        var rows = await db.ShelterChangeLogs.AsNoTracking()
            .Where(x => x.ShelterId == id)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);
        return rows.Select(x => new ShelterChangeDto(x.Id, x.ChangeType.ToString(), x.Details, x.ChangedByUserId, x.CreatedAtUtc)).ToList();
    }

    // ---------- Helpers ----------

    private async Task<ShelterDto> MutateCatalogAsync(Guid id, ShelterChangeType type, Func<Shelter, string> apply, CancellationToken ct)
    {
        user.EnsureCanManageShelterCatalog();
        return await MutateCoreAsync(id, type, apply, ct);
    }

    private async Task<ShelterDto> MutateOperationalAsync(Guid id, ShelterChangeType type, Func<Shelter, string> apply, CancellationToken ct)
    {
        await ShelterAuth.EnsureActiveAssignmentAsync(db, user, id, ct);
        return await MutateCoreAsync(id, type, apply, ct);
    }

    private async Task<ShelterDto> MutateCoreAsync(Guid id, ShelterChangeType type, Func<Shelter, string> apply, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            var shelter = await db.Shelters.Include(s => s.Facilities).FirstOrDefaultAsync(s => s.Id == id, ct)
                          ?? throw new NotFoundException($"Shelter {id} not found.");

            var details = apply(shelter);
            db.ShelterChangeLogs.Add(Log(shelter.Id, type, details));

            try
            {
                await db.SaveChangesAsync(ct);
                return ToDto(shelter);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts)
            {
                db.ChangeTracker.Clear();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("The shelter was modified by someone else. Please reload and try again.");
            }
        }
    }

    private ShelterChangeLog Log(Guid shelterId, ShelterChangeType type, string details) =>
        new(shelterId, type, details, user.UserId ?? Guid.Empty);

    private static PublicShelterDto ToPublicDto(Shelter s) => new(
        s.Id, s.Name, s.Address, s.Latitude, s.Longitude,
        s.Capacity, s.Occupancy, s.AvailableSpaces, s.Status.ToString(),
        s.Facilities.Any(f => f.IsAccessible));

    private static ShelterDto ToDto(Shelter s) => new(
        s.Id, s.Name, s.Address, s.Latitude, s.Longitude,
        s.Capacity, s.Occupancy, s.AvailableSpaces, s.Status.ToString(),
        s.CrisisEventId, s.Type, s.ContactPhone, s.ContactEmail, s.AccessibilityNotes,
        s.Facilities.Any(f => f.IsAccessible),
        s.Facilities.Select(f => new FacilityDto(f.Id, f.Type.ToString(), f.Notes, f.IsAccessible)).ToList());

    private static ShelterAdministratorDto ToAdminDto(ShelterAdministratorAssignment a) => new(
        a.Id, a.ShelterId, a.UserId, a.AssignedByUserId, a.AssignedAtUtc, a.RemovedAtUtc, a.IsActive);
}