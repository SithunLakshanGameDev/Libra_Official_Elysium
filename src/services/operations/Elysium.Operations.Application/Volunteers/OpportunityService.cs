using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Events;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Operations.Application.Volunteers;

public class OpportunityService(
    IOperationsDbContext db,
    ICurrentUser user,
    IEventPublisher events,
    ILogger<OpportunityService> logger) : IOpportunityService
{
    private const int MaxAttempts = 3;

    public async Task<OpportunityDetailDto> CreateAsync(UpsertOpportunityRequest r, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        await ValidateSkillsAsync(r.RequiredSkillId, r.RequiredSkillIds, ct);

        var actor = user.UserId ?? Guid.Empty;
        var task = new VolunteerTask(
            r.Title, r.Description, r.RequiredSkillId, r.ShelterId, r.StartUtc, r.EndUtc, actor,
            r.Category, r.Priority, r.Capacity, r.LocationName, r.Latitude, r.Longitude,
            actor, r.OrganisationId, r.CrisisId, r.ReportingInstructions, r.Source);

        ApplyRequiredSkills(task, r);
        db.VolunteerTasks.Add(task);
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(task.Id, ct);
    }

    public async Task<OpportunityDetailDto> UpdateAsync(Guid id, UpsertOpportunityRequest r, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        await ValidateSkillsAsync(r.RequiredSkillId, r.RequiredSkillIds, ct);

        var task = await LoadTaskWithSkills(id, ct);
        task.UpdateDetails(
            r.Title, r.Description, r.Category, r.Priority, r.Capacity, r.StartUtc, r.EndUtc,
            r.LocationName, r.Latitude, r.Longitude, r.ReportingInstructions, r.RequiredSkillId, r.ShelterId);
        ApplyRequiredSkills(task, r);
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(id, ct);
    }

    public async Task<OpportunityDetailDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var task = await db.VolunteerTasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Opportunity {id} not found.");

        var isManager = user.IsInAnyRole(Roles.VolunteerManagers);
        if (!isManager && task.PublishStatus != OpportunityPublishStatus.Published)
            throw new NotFoundException($"Opportunity {id} not found.");

        return await ToDetailAsync(id, ct);
    }

    public async Task<PagedResult<OpportunitySummaryDto>> SearchAsync(OpportunityQuery query, CancellationToken ct = default)
    {
        var isManager = user.IsAuthenticated && user.IsInAnyRole(Roles.VolunteerManagers);
        var q = db.VolunteerTasks.AsNoTracking().AsQueryable();

        if (!isManager)
            q = q.Where(t => t.PublishStatus == OpportunityPublishStatus.Published);
        else if (query.PublishStatus is { } ps)
            q = q.Where(t => t.PublishStatus == ps);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var t = query.Search.Trim();
            q = q.Where(x => x.Title.Contains(t) || (x.Description != null && x.Description.Contains(t)));
        }
        if (!string.IsNullOrWhiteSpace(query.Category)) q = q.Where(x => x.Category == query.Category.Trim());
        if (query.FromUtc is { } from) q = q.Where(x => x.StartUtc >= from);
        if (query.ToUtc is { } to) q = q.Where(x => x.EndUtc <= to);
        if (query.Priority is { } priority) q = q.Where(x => x.Priority == priority);
        if (query.AvailableOnly == true)
            q = q.Where(x => x.PublishStatus == OpportunityPublishStatus.Published
                             && x.StartUtc > DateTime.UtcNow
                             && x.HeldCount < x.Capacity);

        var total = await q.CountAsync(ct);
        var page = await q.OrderBy(x => x.StartUtc)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);

        var items = page.Select(ToSummary).ToList();
        return new PagedResult<OpportunitySummaryDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<OpportunityDetailDto> SubmitForReviewAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Opportunity {id} not found.");
        task.SubmitForReview();
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(id, ct);
    }

    public async Task<OpportunityDetailDto> PublishAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Opportunity {id} not found.");
        task.Publish();
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(id, ct);
    }

    public async Task<OpportunityDetailDto> CloseAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Opportunity {id} not found.");
        task.Close();
        await ReleaseHeldSeatsForOpportunityAsync(id, ct);
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(id, ct);
    }

    public async Task<OpportunityDetailDto> ArchiveAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Opportunity {id} not found.");
        task.Archive();
        await db.SaveOrConflictAsync(ct);
        return await ToDetailAsync(id, ct);
    }

    public async Task<AssignmentDto> AcceptAsync(Guid opportunityId, CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var volunteer = await db.Volunteers.Include(v => v.Skills).FirstOrDefaultAsync(v => v.UserId == userId, ct)
                        ?? throw new NotFoundException("No volunteer profile exists for the current user.");
        if (volunteer.VerificationStatus != VerificationStatus.Verified)
            throw new ForbiddenException("Only verified volunteers can accept opportunities.");

        for (var attempt = 1; ; attempt++)
        {
            var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == opportunityId, ct)
                       ?? throw new NotFoundException($"Opportunity {opportunityId} not found.");

            if (task.PublishStatus != OpportunityPublishStatus.Published)
                throw new InvalidStateException("This opportunity is not open for volunteers.");
            if (task.StartUtc <= DateTime.UtcNow)
                throw new InvalidStateException("This opportunity has already started.");
            if (!task.VolunteerHasRequiredSkills(volunteer))
                throw new DomainException("You do not have the required skills for this opportunity.");

            var duplicate = await db.TaskAssignments
                .WhereSeatHeld()
                .AnyAsync(a => a.TaskId == opportunityId && a.VolunteerId == volunteer.Id, ct);
            if (duplicate)
                throw new ConflictException("You already have an active request for this opportunity.");

            task.ReserveSlot();
            var assignment = new TaskAssignment(task.Id, volunteer.Id, userId);
            db.TaskAssignments.Add(assignment);
            volunteer.RegisterCommitment();

            try
            {
                await db.SaveChangesAsync(ct);
                await PublishParticipationRequestedAsync(task, volunteer, assignment, ct);
                return AssignmentMapper.ToDto(assignment);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts)
            {
                db.ChangeTracker.Clear();
                continue;
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("The opportunity was modified by someone else. Please retry.");
            }
            catch (DbUpdateException)
            {
                throw new ConflictException("You already have an active request for this opportunity.");
            }
        }
    }

    public async Task<AssignmentDto> CancelMyAssignmentAsync(Guid assignmentId, CancelAssignmentRequest request, CancellationToken ct = default)
    {
        var userId = RequireUserId();
        var volunteer = await db.Volunteers.FirstOrDefaultAsync(v => v.UserId == userId, ct)
                        ?? throw new NotFoundException("No volunteer profile exists for the current user.");

        var assignment = await db.TaskAssignments.FirstOrDefaultAsync(a => a.Id == assignmentId, ct)
                         ?? throw new NotFoundException($"Assignment {assignmentId} not found.");
        if (assignment.VolunteerId != volunteer.Id)
            throw new ForbiddenException("You can only cancel your own assignments.");

        var task = await db.VolunteerTasks.FirstAsync(t => t.Id == assignment.TaskId, ct);
        if (task.StartUtc <= DateTime.UtcNow)
            throw new InvalidStateException("You cannot cancel after the opportunity has started.");
        if (assignment.Status is not (AssignmentStatus.PendingConfirmation or AssignmentStatus.Confirmed or AssignmentStatus.InfoRequested))
            throw new InvalidStateException($"A {assignment.Status} assignment cannot be cancelled by the volunteer.");

        var held = assignment.Status.HoldsSeat();
        assignment.Cancel(userId, request.Reason);
        if (held) task.ReleaseSlot();

        await db.SaveOrConflictAsync(ct);
        await PublishCancelledAsync(task, volunteer, assignment, userId, ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<PagedResult<AssignmentDto>> ListAssignmentsForOpportunityAsync(
        Guid opportunityId, OpportunityAssignmentQuery query, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        if (!await db.VolunteerTasks.AnyAsync(t => t.Id == opportunityId, ct))
            throw new NotFoundException($"Opportunity {opportunityId} not found.");

        var q = db.TaskAssignments.AsNoTracking().Where(a => a.TaskId == opportunityId);
        if (query.Status is { } s) q = q.Where(a => a.Status == s);

        var total = await q.CountAsync(ct);
        var page = await q.OrderByDescending(a => a.AssignedAtUtc)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);

        return new PagedResult<AssignmentDto>(
            page.Select(AssignmentMapper.ToDto).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<AssignmentDto> ConfirmAssignmentAsync(Guid assignmentId, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var actor = user.UserId ?? Guid.Empty;
        var (assignment, task, volunteer) = await LoadAssignmentAsync(assignmentId, ct);
        if (assignment.Status != AssignmentStatus.PendingConfirmation)
            throw new InvalidStateException("Only pending assignments can be confirmed.");
        assignment.Confirm();
        await db.SaveOrConflictAsync(ct);
        await PublishConfirmedAsync(task, volunteer, assignment, actor, ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> RejectAssignmentAsync(Guid assignmentId, ReasonRequest request, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var (assignment, task, _) = await LoadAssignmentAsync(assignmentId, ct);
        var held = assignment.Status.HoldsSeat();
        assignment.Reject(request.Reason);
        if (held) task.ReleaseSlot();
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> RequestInfoAsync(Guid assignmentId, RequestInfoRequest request, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var (assignment, _, _) = await LoadAssignmentAsync(assignmentId, ct);
        assignment.RequestInfo(request.Message);
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> RecordAttendanceAsync(Guid assignmentId, AttendanceRequest request, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var actor = user.UserId ?? Guid.Empty;
        var (assignment, task, _) = await LoadAssignmentAsync(assignmentId, ct);
        if (task.StartUtc > DateTime.UtcNow)
            throw new InvalidStateException("Attendance cannot be recorded before the opportunity starts.");
        assignment.RecordAttendance(request.Attended, actor);
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> CompleteAssignmentAsync(Guid assignmentId, CompleteAssignmentRequest request, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var actor = user.UserId ?? Guid.Empty;
        var (assignment, task, _) = await LoadAssignmentAsync(assignmentId, ct);
        var held = assignment.Status == AssignmentStatus.Confirmed;
        assignment.Complete(actor, request.Notes, request.EvidenceReference, request.Feedback);
        if (held) task.ReleaseSlot();
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    private async Task ReleaseHeldSeatsForOpportunityAsync(Guid opportunityId, CancellationToken ct)
    {
        var held = await db.TaskAssignments
            .WhereSeatHeld()
            .Where(a => a.TaskId == opportunityId)
            .ToListAsync(ct);
        var task = await db.VolunteerTasks.FirstAsync(t => t.Id == opportunityId, ct);
        foreach (var a in held)
        {
            a.Cancel(user.UserId, "Opportunity closed.");
            task.ReleaseSlot();
        }
    }

    private async Task<(TaskAssignment Assignment, VolunteerTask Task, Volunteer Volunteer)> LoadAssignmentAsync(
        Guid assignmentId, CancellationToken ct)
    {
        var assignment = await db.TaskAssignments.FirstOrDefaultAsync(a => a.Id == assignmentId, ct)
                         ?? throw new NotFoundException($"Assignment {assignmentId} not found.");
        var task = await db.VolunteerTasks.FirstAsync(t => t.Id == assignment.TaskId, ct);
        var volunteer = await db.Volunteers.FirstAsync(v => v.Id == assignment.VolunteerId, ct);
        return (assignment, task, volunteer);
    }

    private async Task<VolunteerTask> LoadTaskWithSkills(Guid id, CancellationToken ct) =>
        await db.VolunteerTasks.Include(t => t.RequiredSkills).FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new NotFoundException($"Opportunity {id} not found.");

    private static void ApplyRequiredSkills(VolunteerTask task, UpsertOpportunityRequest r)
    {
        var ids = r.RequiredSkillIds?.Count > 0
            ? r.RequiredSkillIds
            : r.RequiredSkillId is { } single ? [single] : [];
        if (ids.Count > 0)
            task.SetRequiredSkills(ids);
    }

    private async Task ValidateSkillsAsync(Guid? single, IReadOnlyList<Guid>? many, CancellationToken ct)
    {
        var ids = many?.Count > 0 ? many : single is { } s ? (IReadOnlyList<Guid>)[s] : [];
        foreach (var id in ids.Distinct())
        {
            if (!await db.Skills.AnyAsync(s => s.Id == id, ct))
                throw new NotFoundException($"Skill {id} is not in the catalogue.");
        }
    }

    private async Task<OpportunityDetailDto> ToDetailAsync(Guid id, CancellationToken ct)
    {
        var task = await db.VolunteerTasks.AsNoTracking()
            .Include(t => t.RequiredSkills)
            .FirstAsync(t => t.Id == id, ct);
        var skillIds = task.RequiredSkills.Select(s => s.SkillId).ToList();
        return new OpportunityDetailDto(
            task.Id, task.Title, task.Description, task.Category, task.Priority.ToString(),
            task.Capacity, task.HeldCount, task.StartUtc, task.EndUtc, task.PublishStatus.ToString(),
            task.Source.ToString(), task.LocationName, task.Latitude, task.Longitude, task.ReportingInstructions,
            task.RequiredSkillId, skillIds, task.ShelterId, task.OrganisationId, task.CrisisId, task.CoordinatorUserId,
            task.Status.ToString());
    }

    private static OpportunitySummaryDto ToSummary(VolunteerTask t) => new(
        t.Id, t.Title, t.Category, t.Priority.ToString(), t.Capacity, t.HeldCount,
        Math.Max(0, t.Capacity - t.HeldCount), t.StartUtc, t.EndUtc, t.PublishStatus.ToString(),
        t.LocationName, t.ShelterId, t.RequiredSkillId);

    private Guid RequireUserId() =>
        user.IsAuthenticated && user.UserId is { } id ? id : throw new ForbiddenException("Authentication required.");

    private async Task PublishParticipationRequestedAsync(
        VolunteerTask task, Volunteer volunteer, TaskAssignment assignment, CancellationToken ct) =>
        await SafePublishAsync(new VolunteerParticipationRequestedEvent(
            Guid.NewGuid(), DateTime.UtcNow, assignment.Id, assignment.Reference, task.Id,
            volunteer.Id, volunteer.UserId, volunteer.Email, task.Title, task.StartUtc, task.EndUtc, task.ShelterId), ct,
            assignment.Id);

    private async Task PublishConfirmedAsync(
        VolunteerTask task, Volunteer volunteer, TaskAssignment assignment, Guid actor, CancellationToken ct) =>
        await SafePublishAsync(new VolunteerAssignmentConfirmedEvent(
            Guid.NewGuid(), DateTime.UtcNow, assignment.Id, assignment.Reference, task.Id,
            volunteer.Id, volunteer.UserId, volunteer.Email, task.Title, task.StartUtc, task.EndUtc, actor, task.ShelterId), ct,
            assignment.Id);

    private async Task PublishCancelledAsync(
        VolunteerTask task, Volunteer volunteer, TaskAssignment assignment, Guid? actor, CancellationToken ct) =>
        await SafePublishAsync(new VolunteerAssignmentCancelledEvent(
            Guid.NewGuid(), DateTime.UtcNow, assignment.Id, assignment.Reference, task.Id,
            volunteer.Id, volunteer.UserId, task.Title, task.StartUtc, assignment.CancelReason, actor), ct,
            assignment.Id);

    private async Task SafePublishAsync<T>(T evt, CancellationToken ct, Guid assignmentId) where T : class
    {
        try { await events.PublishAsync(evt, ct); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to publish integration event for assignment {AssignmentId}", assignmentId);
        }
    }
}

internal static class AssignmentMapper
{
    public static AssignmentDto ToDto(TaskAssignment a) => new(
        a.Id, a.TaskId, a.VolunteerId, a.Status.ToString(), a.AssignedByUserId, a.AssignedAtUtc,
        a.RespondedAtUtc, a.DeclineReason, a.CompletedAtUtc, a.CompletedByUserId,
        a.CompletionNotes, a.CompletionEvidenceReference, a.Reference, a.CancelReason,
        a.CancelledAtUtc, a.CancelledByUserId, a.Feedback, a.AttendanceRecordedByUserId);
}