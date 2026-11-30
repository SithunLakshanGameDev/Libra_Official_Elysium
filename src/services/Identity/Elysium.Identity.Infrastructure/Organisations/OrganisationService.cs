using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Organisations;
using Elysium.Identity.Domain.Organisations;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Elysium.Identity.Infrastructure.Organisations;

public sealed class OrganisationService(IdentityDbContext db, ICurrentUser actor) : IOrganisationService
{
    private async Task<bool> ActiveAsync(CancellationToken ct) => actor.IsAuthenticated &&
        !string.IsNullOrWhiteSpace(actor.UserId) &&
        await db.Users.AnyAsync(x => x.Id == actor.UserId && x.IsActive, ct);

    private Task<bool> PlatformAdminAsync(CancellationToken ct) =>
        (from membership in db.UserRoles join role in db.Roles on membership.RoleId equals role.Id
         where membership.UserId == actor.UserId && role.Name == IdentityRoles.SystemAdministrator
         select membership).AnyAsync(ct);

    public async Task<bool> CanAccessAsync(Guid organisationId, bool manage, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct)) return false;
        if (await PlatformAdminAsync(ct)) return true;
        return await db.Memberships.AnyAsync(x => x.OrganisationId == organisationId &&
            x.UserId == actor.UserId && (!manage || x.Role == OrganisationRoles.Administrator), ct);
    }

    private static bool ValidReason(string? reason) => reason?.Trim().Length is >= 3 and <= 500;
    private int Denied => actor.IsAuthenticated ? 403 : 401;
    private void Audit(string eventType, object payload, Guid correlationId)
    {
        if (correlationId == Guid.Empty) throw new ArgumentException("A correlation ID is required.");
        db.OutboxMessages.Add(new OutboxMessage
        {
            MessageId = Guid.NewGuid(), EventType = eventType, EventVersion = 1,
            OccurredAtUtc = DateTimeOffset.UtcNow, CorrelationId = correlationId,
            Producer = "IdentityService",
            Payload = JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web))
        });
    }

    public async Task<OrganisationResult<OrganisationView>> CreateAsync(string name, string administratorId,
        string reason, Guid correlationId, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct) || !await PlatformAdminAsync(ct)) return new(Denied);
        name = name?.Trim() ?? "";
        if (name.Length is < 2 or > 200 || !ValidReason(reason)) return new(400, Error: "A name and reason are required.");
        if (!await db.Users.AnyAsync(x => x.Id == administratorId && x.IsActive, ct))
            return new(400, Error: "The initial administrator must be an active account.");
        var normalized = name.ToUpperInvariant();
        if (await db.Organisations.AnyAsync(x => x.NormalizedName == normalized, ct))
            return new(409, Error: "An organisation with that name already exists.");
        var org = new Organisation
        {
            Name = name,
            NormalizedName = normalized,
            Status = OrganisationStatus.Approved
        };
        db.Organisations.Add(org);
        db.Memberships.Add(new Membership { OrganisationId = org.Id, UserId = administratorId,
            Role = OrganisationRoles.Administrator });
        Audit("OrganisationCreated", new { OrganisationId = org.Id, Name = name,
            AdministratorUserId = administratorId, ChangedByUserId = actor.UserId, Reason = reason.Trim() }, correlationId);
        if (!await SaveAsync(ct)) return new(409, Error: "The organisation changed. Reload and retry.");
        return new(201, new(org.Id, org.Name, org.CreatedAtUtc, org.Status.ToString()));
    }

    public async Task<OrganisationResult<Page<OrganisationView>>> ListAsync(int page, int pageSize, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct)) return new(Denied);
        if (!ValidPage(page, pageSize)) return new(400, Error: "Page must be 1-100000 and pageSize 1-100.");
        var query = db.Organisations.AsNoTracking().Where(org => org.Status == OrganisationStatus.Approved);
        if (!await PlatformAdminAsync(ct)) query = query.Where(org => db.Memberships.Any(m =>
            m.OrganisationId == org.Id && m.UserId == actor.UserId));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Name).ThenBy(x => x.Id).Skip((page-1)*pageSize).Take(pageSize)
            .Select(x => new OrganisationView(x.Id, x.Name, x.CreatedAtUtc, x.Status.ToString())).ToListAsync(ct);
        return new(200, new(page, pageSize, total, items));
    }

    public async Task<OrganisationResult<OrganisationView>> GetAsync(Guid id, CancellationToken ct = default)
    {
        if (!await CanAccessAsync(id, false, ct)) return new(Denied);
        var item = await db.Organisations.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new OrganisationView(x.Id, x.Name, x.CreatedAtUtc, x.Status.ToString())).SingleOrDefaultAsync(ct);
        return item is null ? new(404) : new(200, item);
    }

    public async Task<OrganisationResult<Page<MembershipView>>> MembersAsync(Guid id, int page, int pageSize, CancellationToken ct = default)
    {
        if (!await CanAccessAsync(id, false, ct)) return new(Denied);
        if (!ValidPage(page, pageSize)) return new(400, Error: "Page must be 1-100000 and pageSize 1-100.");
        if (!await db.Organisations.AnyAsync(x => x.Id == id, ct)) return new(404);
        var query = db.Memberships.AsNoTracking().Where(x => x.OrganisationId == id);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.UserId).Skip((page-1)*pageSize).Take(pageSize)
            .Select(x => new MembershipView(x.UserId, x.Role, x.JoinedAtUtc)).ToListAsync(ct);
        return new(200, new(page, pageSize, total, items));
    }

    public Task<OrganisationResult<object>> SetMemberAsync(Guid id, string userId, string role,
        string reason, Guid correlationId, CancellationToken ct = default) =>
        ChangeAsync(id, userId, role, reason, correlationId, ct);

    public Task<OrganisationResult<object>> RemoveMemberAsync(Guid id, string userId,
        string reason, Guid correlationId, CancellationToken ct = default) =>
        ChangeAsync(id, userId, null, reason, correlationId, ct);

    private async Task<OrganisationResult<object>> ChangeAsync(Guid id, string userId, string? role,
        string reason, Guid correlationId, CancellationToken ct)
    {
        // Serialize changes before rechecking access and the last-administrator invariant.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (db.Database.IsSqlServer())
        {
            var resource = $"Identity.Organisation:{id:D}";
            await db.Database.ExecuteSqlInterpolatedAsync($@"
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock @Resource={resource},
                    @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
                IF @result < 0 THROW 51000, 'Could not acquire organisation lock.', 1;", ct);
        }
        if (!await CanAccessAsync(id, true, ct)) return new(Denied);
        if (!ValidReason(reason) || string.IsNullOrWhiteSpace(userId) || userId.Length > 128)
            return new(400, Error: "A valid user and reason are required.");
        if (role is not null && role != OrganisationRoles.Administrator && role != OrganisationRoles.Member)
            return new(400, Error: "The membership role is invalid.");
        var org = await db.Organisations.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (org is null) return new(404);
        var membership = await db.Memberships.SingleOrDefaultAsync(x => x.OrganisationId == id && x.UserId == userId, ct);
        if (role is not null && !await db.Users.AnyAsync(x => x.Id == userId && x.IsActive, ct))
            return new(400, Error: "Membership requires an active account.");
        if ((membership is null && role is null) || (membership is not null && membership.Role == role))
            return new(204);
        if (membership?.Role == OrganisationRoles.Administrator && role != OrganisationRoles.Administrator &&
            !await db.Memberships.AnyAsync(m => m.OrganisationId == id && m.UserId != userId &&
                m.Role == OrganisationRoles.Administrator && db.Users.Any(u => u.Id == m.UserId && u.IsActive), ct))
            return new(409, Error: "An organisation must retain an active administrator.");
        var previous = membership?.Role;
        if (role is null) db.Memberships.Remove(membership!);
        else if (membership is null) db.Memberships.Add(new Membership { OrganisationId = id, UserId = userId, Role = role });
        else membership.Role = role;
        org.Version = Guid.NewGuid();
        Audit("OrganisationMembershipChanged", new { OrganisationId = id, UserId = userId,
            PreviousRole = previous, NewRole = role, ChangedByUserId = actor.UserId, Reason = reason.Trim() }, correlationId);
        if (!await SaveAsync(ct)) return new(409, Error: "Membership changed. Reload and retry.");
        await transaction.CommitAsync(ct);
        return new(204);
    }

    private Task<bool> CanReviewApplicationsAsync(CancellationToken ct) =>
        (from membership in db.UserRoles join role in db.Roles on membership.RoleId equals role.Id
         where membership.UserId == actor.UserId &&
               (role.Name == IdentityRoles.SystemAdministrator || role.Name == IdentityRoles.PartnerOfficer)
         select membership).AnyAsync(ct);

    public async Task<OrganisationResult<OrganisationApplicationView>> ApplyAsync(
        string name, string contactEmail, string description, Guid correlationId, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct)) return new(Denied);
        name = name?.Trim() ?? "";
        contactEmail = contactEmail?.Trim() ?? "";
        description = description?.Trim() ?? "";
        if (name.Length is < 2 or > 200 ||
            contactEmail.Length is < 3 or > 256 ||
            description.Length is < 20 or > 2000)
        {
            return new(400, Error: "A valid organisation name, contact email and description are required.");
        }

        var normalized = name.ToUpperInvariant();
        if (await db.Organisations.AnyAsync(x => x.NormalizedName == normalized, ct))
            return new(409, Error: "An organisation with that name already exists.");

        if (await db.Organisations.AnyAsync(
                x => x.RequestedByUserId == actor.UserId && x.Status == OrganisationStatus.Pending, ct))
            return new(409, Error: "You already have a pending organisation application.");

        var org = new Organisation
        {
            Name = name,
            NormalizedName = normalized,
            Status = OrganisationStatus.Pending,
            RequestedByUserId = actor.UserId,
            ContactEmail = contactEmail,
            Description = description
        };
        db.Organisations.Add(org);
        Audit("OrganisationApplicationSubmitted", new
        {
            OrganisationId = org.Id,
            Name = name,
            RequestedByUserId = actor.UserId,
            ContactEmail = contactEmail
        }, correlationId);

        if (!await SaveAsync(ct)) return new(409, Error: "The application could not be saved. Retry.");
        return new(201, ToApplicationView(org));
    }

    public async Task<OrganisationResult<Page<OrganisationApplicationView>>> ListApplicationsAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct) || !await CanReviewApplicationsAsync(ct)) return new(Denied);
        if (!ValidPage(page, pageSize)) return new(400, Error: "Page must be 1-100000 and pageSize 1-100.");

        var query = db.Organisations.AsNoTracking()
            .Where(x => x.Status == OrganisationStatus.Pending ||
                        x.Status == OrganisationStatus.Rejected ||
                        (x.Status == OrganisationStatus.Approved && x.RequestedByUserId != null));
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.CreatedAtUtc).ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new OrganisationApplicationView(
                x.Id, x.Name, x.Status.ToString(), x.ContactEmail ?? "", x.Description ?? "",
                x.RequestedByUserId ?? "", x.CreatedAtUtc, x.ReviewedAtUtc, x.ReviewReason))
            .ToListAsync(ct);
        return new(200, new(page, pageSize, total, items));
    }

    public async Task<OrganisationResult<OrganisationApplicationView>> ReviewApplicationAsync(
        Guid id, bool approve, string reason, Guid correlationId, CancellationToken ct = default)
    {
        if (!await ActiveAsync(ct) || !await CanReviewApplicationsAsync(ct)) return new(Denied);
        if (!ValidReason(reason)) return new(400, Error: "A valid reason is required.");

        var org = await db.Organisations.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (org is null) return new(404);
        if (org.Status != OrganisationStatus.Pending)
            return new(409, Error: "Only pending applications can be reviewed.");

        org.Status = approve ? OrganisationStatus.Approved : OrganisationStatus.Rejected;
        org.ReviewedAtUtc = DateTimeOffset.UtcNow;
        org.ReviewedByUserId = actor.UserId;
        org.ReviewReason = reason.Trim();
        org.Version = Guid.NewGuid();

        if (approve && !string.IsNullOrWhiteSpace(org.RequestedByUserId))
        {
            if (!await db.Memberships.AnyAsync(
                    m => m.OrganisationId == org.Id && m.UserId == org.RequestedByUserId, ct))
            {
                db.Memberships.Add(new Membership
                {
                    OrganisationId = org.Id,
                    UserId = org.RequestedByUserId,
                    Role = OrganisationRoles.Administrator
                });
            }
        }

        Audit(approve ? "OrganisationApplicationApproved" : "OrganisationApplicationRejected", new
        {
            OrganisationId = org.Id,
            RequestedByUserId = org.RequestedByUserId,
            ReviewedByUserId = actor.UserId,
            Reason = reason.Trim()
        }, correlationId);

        if (!await SaveAsync(ct)) return new(409, Error: "The application changed. Reload and retry.");
        return new(200, ToApplicationView(org));
    }

    private static OrganisationApplicationView ToApplicationView(Organisation org) =>
        new(org.Id, org.Name, org.Status.ToString(), org.ContactEmail ?? "", org.Description ?? "",
            org.RequestedByUserId ?? "", org.CreatedAtUtc, org.ReviewedAtUtc, org.ReviewReason);

    private static bool ValidPage(int page, int size) => page is >= 1 and <= 100000 && size is >= 1 and <= 100;
    private async Task<bool> SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); return true; }
        catch (DbUpdateConcurrencyException) { db.ChangeTracker.Clear(); return false; }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        { db.ChangeTracker.Clear(); return false; }
    }
}
