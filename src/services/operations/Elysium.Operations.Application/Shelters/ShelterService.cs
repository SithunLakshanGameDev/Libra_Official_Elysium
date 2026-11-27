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
        user.EnsureCanManageShelters();

        var shelter = new Shelter(r.Name, r.Address ?? string.Empty, r.Latitude, r.Longitude, r.Capacity, r.CrisisEventId);
        foreach (var f in r.Facilities ?? [])
            shelter.AddFacility(new ShelterFacility(shelter.Id, f.Type, f.Notes, f.IsAccessible));

        db.Shelters.Add(shelter);
        db.ShelterChangeLogs.Add(Log(shelter.Id, ShelterChangeType.Created,
            $"Created '{shelter.Name}' with capacity {shelter.Capacity}."));
        await db.SaveChangesAsync(ct);
        return ToDto(shelter);
    }

    public Task<ShelterDto> UpdateDetailsAsync(Guid id, UpdateShelterRequest r, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.DetailsUpdated, s =>
        {
            s.UpdateDetails(r.Name, r.Address ?? string.Empty, r.Latitude, r.Longitude);
            return $"Details updated: '{s.Name}', '{s.Address}'.";
        }, ct);

    public Task<ShelterDto> ChangeCapacityAsync(Guid id, int capacity, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.CapacityChanged, s =>
        {
            var old = s.Capacity;
            s.ChangeCapacity(capacity);
            return $"Capacity changed {old} -> {s.Capacity}.";
        }, ct);

    public Task<ShelterDto> OpenAsync(Guid id, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.Opened, s => { s.Open(); return $"Shelter opened (status {s.Status})."; }, ct);

    public Task<ShelterDto> CloseAsync(Guid id, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.Closed, s => { s.Close(); return "Shelter closed."; }, ct);

    public Task<ShelterDto> CheckInAsync(Guid id, int people, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.CheckIn, s =>
        {
            s.CheckIn(people);
            return $"Checked in {people}. Occupancy {s.Occupancy}/{s.Capacity}.";
        }, ct);

    public Task<ShelterDto> CheckOutAsync(Guid id, int people, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.CheckOut, s =>
        {
            s.CheckOut(people);
            return $"Checked out {people}. Occupancy {s.Occupancy}/{s.Capacity}.";
        }, ct);

    public Task<ShelterDto> AddFacilityAsync(Guid id, FacilityRequest r, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.FacilityAdded, s =>
        {
            s.AddFacility(new ShelterFacility(s.Id, r.Type, r.Notes, r.IsAccessible));
            return $"Facility added: {r.Type} (accessible: {r.IsAccessible}).";
        }, ct);

    public Task<ShelterDto> RemoveFacilityAsync(Guid id, Guid facilityId, CancellationToken ct = default) =>
        MutateAsync(id, ShelterChangeType.FacilityRemoved, s =>
        {
            var removed = s.RemoveFacility(facilityId)
                          ?? throw new NotFoundException($"Facility {facilityId} not found on shelter {id}.");
            return $"Facility removed: {removed.Type}.";
        }, ct);

    // ---------- Queries ----------

    public async Task<ShelterDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var shelter = await db.Shelters.AsNoTracking().Include(s => s.Facilities)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException($"Shelter {id} not found.");
        return ToDto(shelter);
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

    public async Task<IReadOnlyList<ShelterChangeDto>> GetHistoryAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanReviewShelterHistory();
        if (!await db.Shelters.AnyAsync(s => s.Id == id, ct))
            throw new NotFoundException($"Shelter {id} not found.");

        var rows = await db.ShelterChangeLogs.AsNoTracking()
            .Where(x => x.ShelterId == id)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);
        return rows.Select(x => new ShelterChangeDto(x.Id, x.ChangeType.ToString(), x.Details, x.ChangedByUserId, x.CreatedAtUtc)).ToList();
    }

    // ---------- Helpers ----------

    /// <summary>
    /// Loads the shelter, applies a domain operation, records the change and saves.
    /// On a concurrent update (rowversion mismatch) it reloads fresh data and re-applies the
    /// operation, so capacity rules are always re-checked against the latest occupancy.
    /// </summary>
    private async Task<ShelterDto> MutateAsync(Guid id, ShelterChangeType type, Func<Shelter, string> apply, CancellationToken ct)
    {
        user.EnsureCanManageShelters();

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

    private static ShelterDto ToDto(Shelter s) => new(
        s.Id, s.Name, s.Address, s.Latitude, s.Longitude,
        s.Capacity, s.Occupancy, s.AvailableSpaces, s.Status.ToString(),
        s.CrisisEventId, s.Facilities.Any(f => f.IsAccessible),
        s.Facilities.Select(f => new FacilityDto(f.Id, f.Type.ToString(), f.Notes, f.IsAccessible)).ToList());
}
