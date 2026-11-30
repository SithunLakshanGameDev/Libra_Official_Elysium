using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Volunteers;

public class VolunteerService(IOperationsDbContext db, ICurrentUser user) : IVolunteerService
{
    private static readonly AssignmentStatus[] ActiveAssignment = AssignmentStatusRules.HoldsSeat;

    public async Task<VolunteerDto> RegisterAsync(RegisterVolunteerRequest r, CancellationToken ct = default)
    {
        var userId = RequireUserId();
        if (await db.Volunteers.AnyAsync(v => v.UserId == userId, ct))
            throw new ConflictException("A volunteer profile already exists for this user.");

        var email = string.IsNullOrWhiteSpace(r.Email) ? user.Email : r.Email;
        var volunteer = new Volunteer(
            userId, r.FullName, r.Phone, email, r.Area, r.Experience, r.PreferredCategories,
            r.EmergencyContactName, r.EmergencyContactPhone, r.AdditionalInfo);
        volunteer.SubmitForReview();
        db.Volunteers.Add(volunteer);
        await db.SaveOrConflictAsync(ct);
        return await ReloadAsync(volunteer.Id, ct);
    }

    public async Task<VolunteerMeStatusDto> GetMyStatusAsync(CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var v = await db.Volunteers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        return v is null
            ? new VolunteerMeStatusDto(false, null)
            : new VolunteerMeStatusDto(true, v.VerificationStatus.ToString());
    }

    public async Task<VolunteerDto> GetMeAsync(CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var v = await WithDetails().AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct)
                ?? throw new NotFoundException("No volunteer profile exists for the current user.");
        return ToDto(v);
    }

    public async Task<VolunteerDto> UpdateMeAsync(UpdateVolunteerRequest r, CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var v = await db.Volunteers.FirstOrDefaultAsync(x => x.UserId == userId, ct)
                ?? throw new NotFoundException("No volunteer profile exists for the current user.");
        v.UpdateProfile(
            r.FullName, r.Phone, r.Area, r.Experience, r.PreferredCategories,
            r.EmergencyContactName, r.EmergencyContactPhone, r.AdditionalInfo);
        await db.SaveOrConflictAsync(ct);
        return await ReloadAsync(v.Id, ct);
    }

    public async Task<VolunteerDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var v = await WithDetails().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException($"Volunteer {id} not found.");
        EnsureSelfOrManager(v);
        return ToDto(v);
    }

    public async Task<PagedResult<VolunteerSummaryDto>> SearchAsync(VolunteerQuery query, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var q = db.Volunteers.AsNoTracking().AsQueryable();
        if (query.Status is { } status) q = q.Where(v => v.VerificationStatus == status);
        if (query.SkillId is { } skillId) q = q.Where(v => v.Skills.Any(s => s.SkillId == skillId));
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var t = query.Search.Trim();
            q = q.Where(v => v.FullName.Contains(t) || (v.Email != null && v.Email.Contains(t)));
        }

        var total = await q.CountAsync(ct);
        var page = await q.OrderBy(v => v.FullName)
            .Include(v => v.Skills).ThenInclude(s => s.Skill)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);

        var items = page.Select(v => new VolunteerSummaryDto(
            v.Id, v.FullName, v.Email, Mask(v.Phone), v.VerificationStatus.ToString(), SkillNames(v))).ToList();
        return new PagedResult<VolunteerSummaryDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<PagedResult<EligibleVolunteerDto>> FindEligibleAsync(EligibleVolunteerQuery query, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        if (query.ToUtc <= query.FromUtc) throw new DomainException("ToUtc must be after FromUtc.");

        var windowStart = query.FromUtc;
        var windowEnd = query.ToUtc;

        var busyIds = await (from a in db.TaskAssignments
                             join t in db.VolunteerTasks on a.TaskId equals t.Id
                             where (a.Status == AssignmentStatus.PendingConfirmation
                                    || a.Status == AssignmentStatus.Confirmed
                                    || a.Status == AssignmentStatus.InfoRequested)
                                   && t.StartUtc < windowEnd && t.EndUtc > windowStart
                             select a.VolunteerId).Distinct().ToListAsync(ct);

        var q = db.Volunteers.AsNoTracking()
            .Where(v => v.VerificationStatus == VerificationStatus.Verified)
            .Where(v => v.Availability.Any(a => a.FromUtc <= windowStart && a.ToUtc >= windowEnd))
            .Where(v => !busyIds.Contains(v.Id));

        if (query.SkillId is { } skillId) q = q.Where(v => v.Skills.Any(s => s.SkillId == skillId));

        var total = await q.CountAsync(ct);
        var page = await q.OrderBy(v => v.FullName)
            .Include(v => v.Skills).ThenInclude(s => s.Skill)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .ToListAsync(ct);

        var items = page.Select(v => new EligibleVolunteerDto(v.Id, v.FullName, SkillNames(v))).ToList();
        return new PagedResult<EligibleVolunteerDto>(items, query.Page, query.PageSize, total);
    }

    public Task<VolunteerDto> ReviewAsync(Guid id, CancellationToken ct = default) =>
        ManagerMutateAsync(id, v => v.MarkUnderReview(user.UserId ?? Guid.Empty), ct);

    public Task<VolunteerDto> VerifyAsync(Guid id, CancellationToken ct = default) =>
        ManagerMutateAsync(id, v => v.Verify(user.UserId ?? Guid.Empty), ct);

    public Task<VolunteerDto> RejectAsync(Guid id, string reason, CancellationToken ct = default) =>
        ManagerMutateAsync(id, v => v.Reject(user.UserId ?? Guid.Empty, reason), ct);

    public Task<VolunteerDto> SuspendAsync(Guid id, string reason, CancellationToken ct = default) =>
        ManagerMutateAsync(id, v => v.Suspend(user.UserId ?? Guid.Empty, reason), ct);

    public async Task<VolunteerDto> AddSkillAsync(Guid id, Guid skillId, CancellationToken ct = default)
    {
        if (!await db.Skills.AnyAsync(s => s.Id == skillId, ct))
            throw new NotFoundException($"Skill {skillId} is not in the catalogue.");
        return await SelfOrManagerMutateAsync(id, v => v.AddSkill(skillId), ct);
    }

    public Task<VolunteerDto> RemoveSkillAsync(Guid id, Guid skillId, CancellationToken ct = default) =>
        SelfOrManagerMutateAsync(id, v =>
        {
            if (!v.RemoveSkill(skillId)) throw new NotFoundException("The volunteer does not have this skill.");
        }, ct);

    public Task<VolunteerDto> AddAvailabilityAsync(Guid id, AvailabilityRequest r, CancellationToken ct = default) =>
        SelfOrManagerMutateAsync(id, v => v.AddAvailability(r.FromUtc, r.ToUtc), ct);

    public Task<VolunteerDto> RemoveAvailabilityAsync(Guid id, Guid slotId, CancellationToken ct = default) =>
        SelfOrManagerMutateAsync(id, v =>
        {
            if (!v.RemoveAvailability(slotId)) throw new NotFoundException("Availability slot not found.");
        }, ct);

    private async Task<VolunteerDto> ManagerMutateAsync(Guid id, Action<Volunteer> apply, CancellationToken ct)
    {
        user.EnsureCanManageVolunteers();
        var v = await WithDetails().FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException($"Volunteer {id} not found.");
        apply(v);
        await db.SaveOrConflictAsync(ct);
        return await ReloadAsync(id, ct);
    }

    private async Task<VolunteerDto> SelfOrManagerMutateAsync(Guid id, Action<Volunteer> apply, CancellationToken ct)
    {
        var v = await WithDetails().FirstOrDefaultAsync(x => x.Id == id, ct)
                ?? throw new NotFoundException($"Volunteer {id} not found.");
        EnsureSelfOrManager(v);
        EnsureVerifiedIfSelf(v);
        apply(v);
        await db.SaveOrConflictAsync(ct);
        return await ReloadAsync(id, ct);
    }

    private IQueryable<Volunteer> WithDetails() =>
        db.Volunteers.Include(v => v.Skills).ThenInclude(s => s.Skill).Include(v => v.Availability);

    private async Task<VolunteerDto> ReloadAsync(Guid id, CancellationToken ct) =>
        ToDto(await WithDetails().AsNoTracking().FirstAsync(v => v.Id == id, ct));

    private Guid RequireUserId() =>
        user.IsAuthenticated && user.UserId is { } id ? id : throw new ForbiddenException("Authentication required.");

    private void EnsureSelfOrManager(Volunteer v)
    {
        if (user.IsInAnyRole(Roles.VolunteerManagers)) return;
        if (user.IsAuthenticated && user.UserId == v.UserId) return;
        throw new ForbiddenException("You can only access your own volunteer profile.");
    }

    private void EnsureVerifiedIfSelf(Volunteer v)
    {
        if (user.IsInAnyRole(Roles.VolunteerManagers)) return;
        if (user.UserId == v.UserId && v.VerificationStatus != VerificationStatus.Verified)
            throw new ForbiddenException("Only verified volunteers can update skills and availability.");
    }

    private static string? Mask(string? phone) =>
        phone is null ? null : phone.Length <= 4 ? "****" : new string('*', phone.Length - 4) + phone[^4..];

    private static IReadOnlyList<string> SkillNames(Volunteer v) =>
        v.Skills.Select(s => s.Skill?.Name ?? string.Empty).OrderBy(n => n).ToList();

    private static VolunteerDto ToDto(Volunteer v) => new(
        v.Id, v.UserId, v.FullName, v.Email, v.Phone, v.VerificationStatus.ToString(), v.VerifiedAtUtc,
        v.Area, v.Experience, v.PreferredCategories, v.EmergencyContactName, v.EmergencyContactPhone, v.AdditionalInfo,
        v.ReviewedByUserId,
        v.Skills.Select(s => new VolunteerSkillDto(s.SkillId, s.Skill?.Name ?? string.Empty)).ToList(),
        v.Availability.OrderBy(a => a.FromUtc).Select(a => new AvailabilityDto(a.Id, a.FromUtc, a.ToUtc)).ToList());
}