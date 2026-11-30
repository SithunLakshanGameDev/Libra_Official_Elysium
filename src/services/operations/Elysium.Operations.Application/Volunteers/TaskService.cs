using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Events;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Operations.Application.Volunteers;

public class TaskService(IOperationsDbContext db, ICurrentUser user, IEventPublisher events, ILogger<TaskService> logger)
    : ITaskService
{
    private const int MaxAttempts = 3;
    private static readonly AssignmentStatus[] Active = AssignmentStatusRules.HoldsSeat;
    private static readonly AssignmentStatus[] Current = AssignmentStatusRules.HoldsSeat
        .Concat([AssignmentStatus.Completed]).ToArray();

    public async Task<TaskDto> CreateAsync(CreateTaskRequest r, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        if (r.RequiredSkillId is { } skillId && !await db.Skills.AnyAsync(s => s.Id == skillId, ct))
            throw new NotFoundException($"Skill {skillId} is not in the catalogue.");

        var task = new VolunteerTask(r.Title, r.Description, r.RequiredSkillId, r.ShelterId,
            r.StartUtc, r.EndUtc, user.UserId ?? Guid.Empty);
        db.VolunteerTasks.Add(task);
        await db.SaveOrConflictAsync(ct);
        return ToDto(task, null);
    }

    public async Task<TaskDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
                   ?? throw new NotFoundException($"Task {id} not found.");
        var assignment = await db.TaskAssignments.AsNoTracking()
            .FirstOrDefaultAsync(a => a.TaskId == id && (
                a.Status == AssignmentStatus.PendingConfirmation
                || a.Status == AssignmentStatus.Confirmed
                || a.Status == AssignmentStatus.InfoRequested
                || a.Status == AssignmentStatus.Completed), ct);
        return ToDto(task, assignment is null ? null : AssignmentMapper.ToDto(assignment));
    }

    public async Task<PagedResult<TaskDto>> SearchAsync(TaskQuery query, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var q = db.VolunteerTasks.AsNoTracking().AsQueryable();
        if (query.Status is { } status) q = q.Where(t => t.Status == status);
        if (query.ShelterId is { } shelterId) q = q.Where(t => t.ShelterId == shelterId);

        var total = await q.CountAsync(ct);
        var tasks = await q.OrderBy(t => t.StartUtc)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);

        var ids = tasks.Select(t => t.Id).ToList();
        var assignments = await db.TaskAssignments.AsNoTracking()
            .Where(a => ids.Contains(a.TaskId) && (
                a.Status == AssignmentStatus.PendingConfirmation
                || a.Status == AssignmentStatus.Confirmed
                || a.Status == AssignmentStatus.InfoRequested
                || a.Status == AssignmentStatus.Completed)).ToListAsync(ct);
        var byTask = assignments.GroupBy(a => a.TaskId).ToDictionary(g => g.Key, g => g.First());

        var items = tasks.Select(t => ToDto(t, byTask.TryGetValue(t.Id, out var a) ? AssignmentMapper.ToDto(a) : null)).ToList();
        return new PagedResult<TaskDto>(items, query.Page, query.PageSize, total);
    }

    public async Task<TaskDto> CancelAsync(Guid taskId, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == taskId, ct)
                   ?? throw new NotFoundException($"Task {taskId} not found.");
        task.Cancel();
        var active = await db.TaskAssignments.WhereSeatHeld().Where(a => a.TaskId == taskId).ToListAsync(ct);
        foreach (var a in active)
        {
            a.Cancel(user.UserId, "Task cancelled.");
            task.ReleaseSlot();
        }
        await db.SaveOrConflictAsync(ct);
        return ToDto(task, null);
    }

    public async Task<TaskDto> AssignAsync(Guid taskId, Guid volunteerId, CancellationToken ct = default)
    {
        user.EnsureCanManageVolunteers();
        var actor = user.UserId ?? Guid.Empty;

        for (var attempt = 1; ; attempt++)
        {
            var task = await db.VolunteerTasks.FirstOrDefaultAsync(t => t.Id == taskId, ct)
                       ?? throw new NotFoundException($"Task {taskId} not found.");
            var volunteer = await db.Volunteers.Include(v => v.Skills).Include(v => v.Availability)
                                .FirstOrDefaultAsync(v => v.Id == volunteerId, ct)
                            ?? throw new NotFoundException($"Volunteer {volunteerId} not found.");

            if (task.Status != VolunteerTaskStatus.Open)
                throw new InvalidStateException($"Task is {task.Status} and cannot be assigned.");
            await EnsureEligibleAsync(volunteer, task, ct);

            task.MarkAssigned();
            var assignment = new TaskAssignment(task.Id, volunteer.Id, actor);
            assignment.Confirm();
            db.TaskAssignments.Add(assignment);
            volunteer.RegisterCommitment();

            try { await db.SaveChangesAsync(ct); }
            catch (DbUpdateConcurrencyException) when (attempt < MaxAttempts) { db.ChangeTracker.Clear(); continue; }
            catch (DbUpdateConcurrencyException)
            { throw new ConflictException("The task or volunteer was modified by someone else. Please retry."); }
            catch (DbUpdateException)
            { throw new ConflictException("This task already has an active assignment."); }

            await PublishAssignedAsync(task, volunteer, assignment, actor, ct);
            return ToDto(task, AssignmentMapper.ToDto(assignment));
        }
    }

    public async Task<AssignmentDto> AcceptAsync(Guid assignmentId, CancellationToken ct = default)
    {
        var (assignment, task, volunteer) = await LoadAsync(assignmentId, ct);
        EnsureVerifiedAssignee(volunteer);
        assignment.Accept();
        task.MarkAccepted();
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> DeclineAsync(Guid assignmentId, string reason, CancellationToken ct = default)
    {
        var (assignment, task, volunteer) = await LoadAsync(assignmentId, ct);
        EnsureAssignee(volunteer);
        var held = assignment.Status.HoldsSeat();
        assignment.Decline(reason);
        if (held) task.ReleaseSlot();
        task.Reopen();
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<AssignmentDto> CompleteAsync(Guid assignmentId, CompleteTaskRequest r, CancellationToken ct = default)
    {
        var (assignment, task, volunteer) = await LoadAsync(assignmentId, ct);
        if (!user.IsInAnyRole(Roles.VolunteerManagers)) EnsureAssignee(volunteer);
        var held = assignment.Status == AssignmentStatus.Confirmed;
        assignment.Complete(user.UserId ?? Guid.Empty, r.Notes, r.EvidenceReference, r.Feedback);
        if (held) task.ReleaseSlot();
        task.Complete();
        await db.SaveOrConflictAsync(ct);
        return AssignmentMapper.ToDto(assignment);
    }

    public async Task<IReadOnlyList<MyAssignmentDto>> GetMyAssignmentsAsync(CancellationToken ct = default)
    {
        if (!user.IsAuthenticated || user.UserId is not { } userId) throw new ForbiddenException("Authentication required.");
        var volunteer = await db.Volunteers.AsNoTracking().FirstOrDefaultAsync(v => v.UserId == userId, ct)
                        ?? throw new NotFoundException("No volunteer profile exists for the current user.");

        var rows = await (from a in db.TaskAssignments.AsNoTracking()
                          join t in db.VolunteerTasks.AsNoTracking() on a.TaskId equals t.Id
                          where a.VolunteerId == volunteer.Id
                          orderby a.AssignedAtUtc descending
                          select new { a, t }).ToListAsync(ct);
        return rows.Select(x => new MyAssignmentDto(
            AssignmentMapper.ToDto(x.a), x.t.Title, x.t.StartUtc, x.t.EndUtc, x.t.Category, x.a.Reference)).ToList();
    }

    private async Task EnsureEligibleAsync(Volunteer volunteer, VolunteerTask task, CancellationToken ct)
    {
        if (volunteer.VerificationStatus != VerificationStatus.Verified)
            throw new DomainException("Volunteer is not verified and cannot be assigned.");
        if (!task.VolunteerHasRequiredSkills(volunteer))
            throw new DomainException("Volunteer does not have the required skill.");
        if (!volunteer.Availability.Any(a => a.FromUtc <= task.StartUtc && a.ToUtc >= task.EndUtc))
            throw new DomainException("Volunteer is not available for the whole task period.");

        var start = task.StartUtc;
        var end = task.EndUtc;
        var vid = volunteer.Id;
        var overlaps = await (from a in db.TaskAssignments
                              join t in db.VolunteerTasks on a.TaskId equals t.Id
                              where a.VolunteerId == vid
                                    && (a.Status == AssignmentStatus.PendingConfirmation
                                        || a.Status == AssignmentStatus.Confirmed
                                        || a.Status == AssignmentStatus.InfoRequested)
                                    && t.StartUtc < end && t.EndUtc > start
                              select a.Id).AnyAsync(ct);
        if (overlaps) throw new DomainException("Volunteer already has an overlapping assignment.");
    }

    private async Task<(TaskAssignment Assignment, VolunteerTask Task, Volunteer Volunteer)> LoadAsync(Guid assignmentId, CancellationToken ct)
    {
        if (!user.IsAuthenticated) throw new ForbiddenException("Authentication required.");
        var assignment = await db.TaskAssignments.FirstOrDefaultAsync(a => a.Id == assignmentId, ct)
                         ?? throw new NotFoundException($"Assignment {assignmentId} not found.");
        var task = await db.VolunteerTasks.FirstAsync(t => t.Id == assignment.TaskId, ct);
        var volunteer = await db.Volunteers.FirstAsync(v => v.Id == assignment.VolunteerId, ct);
        return (assignment, task, volunteer);
    }

    private void EnsureAssignee(Volunteer volunteer)
    {
        if (!user.IsAuthenticated || user.UserId != volunteer.UserId)
            throw new ForbiddenException("Only the assigned volunteer can perform this action.");
    }

    private void EnsureVerifiedAssignee(Volunteer volunteer)
    {
        EnsureAssignee(volunteer);
        if (volunteer.VerificationStatus != VerificationStatus.Verified)
            throw new ForbiddenException("Only verified volunteers can accept assignments.");
    }

    private async Task PublishAssignedAsync(VolunteerTask task, Volunteer volunteer, TaskAssignment assignment, Guid actor, CancellationToken ct)
    {
        try
        {
            await events.PublishAsync(new VolunteerAssignedEvent(
                Guid.NewGuid(), DateTime.UtcNow, assignment.Id, task.Id, volunteer.Id, volunteer.UserId,
                task.ShelterId, actor, task.Title, task.StartUtc, task.EndUtc), ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to publish VolunteerAssigned for assignment {AssignmentId}", assignment.Id);
        }
    }

    private static TaskDto ToDto(VolunteerTask t, AssignmentDto? current) => new(
        t.Id, t.Title, t.Description, t.RequiredSkillId, t.ShelterId, t.StartUtc, t.EndUtc, t.Status.ToString(), current);
}