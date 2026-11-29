using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum VolunteerTaskStatus { Open = 0, Assigned = 1, Accepted = 2, Completed = 3, Cancelled = 4 }

public enum TaskPriority { Low = 0, Normal = 1, High = 2, Critical = 3 }

public enum OpportunityPublishStatus { Draft = 0, PendingReview = 1, Published = 2, Closed = 3, Archived = 4 }

public enum OpportunitySource { Coordinator = 0, LogisticsRequest = 1 }

/// <summary>
/// Volunteer opportunity (stored in VolunteerTasks). Legacy task status coexists with PublishStatus for gradual migration.
/// </summary>
public class VolunteerTask : Entity
{
    private readonly List<VolunteerTaskRequiredSkill> _requiredSkills = [];

    private VolunteerTask() { } // EF Core

    public VolunteerTask(
        string title,
        string? description,
        Guid? requiredSkillId,
        Guid? shelterId,
        DateTime startUtc,
        DateTime endUtc,
        Guid createdByUserId,
        string? category = null,
        TaskPriority priority = TaskPriority.Normal,
        int capacity = 1,
        string? locationName = null,
        double? latitude = null,
        double? longitude = null,
        Guid? coordinatorUserId = null,
        Guid? organisationId = null,
        Guid? crisisId = null,
        string? reportingInstructions = null,
        OpportunitySource source = OpportunitySource.Coordinator)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Task title is required.");
        if (endUtc <= startUtc) throw new DomainException("Task end must be after start.");
        if (capacity < 1) throw new DomainException("Capacity must be at least 1.");
        Title = title.Trim();
        Description = description?.Trim();
        RequiredSkillId = requiredSkillId;
        ShelterId = shelterId;
        StartUtc = startUtc;
        EndUtc = endUtc;
        CreatedByUserId = createdByUserId;
        Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
        Priority = priority;
        Capacity = capacity;
        HeldCount = 0;
        LocationName = string.IsNullOrWhiteSpace(locationName) ? null : locationName.Trim();
        Latitude = latitude;
        Longitude = longitude;
        CoordinatorUserId = coordinatorUserId ?? createdByUserId;
        OrganisationId = organisationId;
        CrisisId = crisisId;
        ReportingInstructions = string.IsNullOrWhiteSpace(reportingInstructions) ? null : reportingInstructions.Trim();
        Source = source;
        PublishStatus = OpportunityPublishStatus.Draft;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? Category { get; private set; }
    public TaskPriority Priority { get; private set; } = TaskPriority.Normal;
    public int Capacity { get; private set; } = 1;
    public int HeldCount { get; private set; }

    public Guid? RequiredSkillId { get; private set; }
    public IReadOnlyCollection<VolunteerTaskRequiredSkill> RequiredSkills => _requiredSkills;

    public Guid? ShelterId { get; private set; }
    public string? LocationName { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }

    public DateTime StartUtc { get; private set; }
    public DateTime EndUtc { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public Guid? CoordinatorUserId { get; private set; }
    public Guid? OrganisationId { get; private set; }
    public Guid? CrisisId { get; private set; }
    public string? ReportingInstructions { get; private set; }
    public OpportunitySource Source { get; private set; } = OpportunitySource.Coordinator;
    public OpportunityPublishStatus PublishStatus { get; private set; } = OpportunityPublishStatus.Draft;

    public VolunteerTaskStatus Status { get; private set; } = VolunteerTaskStatus.Open;

    public void UpdateDetails(
        string title,
        string? description,
        string? category,
        TaskPriority priority,
        int capacity,
        DateTime startUtc,
        DateTime endUtc,
        string? locationName,
        double? latitude,
        double? longitude,
        string? reportingInstructions,
        Guid? requiredSkillId,
        Guid? shelterId)
    {
        if (PublishStatus is OpportunityPublishStatus.Closed or OpportunityPublishStatus.Archived)
            throw new InvalidStateException($"A {PublishStatus} opportunity cannot be edited.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Task title is required.");
        if (endUtc <= startUtc) throw new DomainException("Task end must be after start.");
        if (capacity < HeldCount) throw new DomainException("Capacity cannot be less than current held seats.");
        if (capacity < 1) throw new DomainException("Capacity must be at least 1.");

        Title = title.Trim();
        Description = description?.Trim();
        Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
        Priority = priority;
        Capacity = capacity;
        StartUtc = startUtc;
        EndUtc = endUtc;
        LocationName = string.IsNullOrWhiteSpace(locationName) ? null : locationName.Trim();
        Latitude = latitude;
        Longitude = longitude;
        ReportingInstructions = string.IsNullOrWhiteSpace(reportingInstructions) ? null : reportingInstructions.Trim();
        RequiredSkillId = requiredSkillId;
        ShelterId = shelterId;
        Touch();
    }

    public void SetRequiredSkills(IEnumerable<Guid> skillIds)
    {
        if (PublishStatus is OpportunityPublishStatus.Closed or OpportunityPublishStatus.Archived)
            throw new InvalidStateException($"A {PublishStatus} opportunity cannot be edited.");
        var ids = skillIds.Distinct().ToList();
        _requiredSkills.Clear();
        foreach (var id in ids)
            _requiredSkills.Add(new VolunteerTaskRequiredSkill(Id, id));
        RequiredSkillId = ids.Count == 1 ? ids[0] : ids.Count == 0 ? null : RequiredSkillId;
        Touch();
    }

    public void AddRequiredSkill(Guid skillId)
    {
        if (_requiredSkills.Any(s => s.SkillId == skillId)) return;
        _requiredSkills.Add(new VolunteerTaskRequiredSkill(Id, skillId));
        Touch();
    }

    public void SubmitForReview()
    {
        if (PublishStatus != OpportunityPublishStatus.Draft)
            throw new InvalidStateException("Only draft opportunities can be submitted for review.");
        PublishStatus = OpportunityPublishStatus.PendingReview;
        Touch();
    }

    public void Publish()
    {
        if (PublishStatus is not (OpportunityPublishStatus.Draft or OpportunityPublishStatus.PendingReview))
            throw new InvalidStateException($"A {PublishStatus} opportunity cannot be published.");
        PublishStatus = OpportunityPublishStatus.Published;
        Touch();
    }

    public void Close()
    {
        if (PublishStatus != OpportunityPublishStatus.Published)
            throw new InvalidStateException("Only published opportunities can be closed.");
        PublishStatus = OpportunityPublishStatus.Closed;
        Status = VolunteerTaskStatus.Cancelled;
        Touch();
    }

    public void Archive()
    {
        if (PublishStatus != OpportunityPublishStatus.Closed)
            throw new InvalidStateException("Only closed opportunities can be archived.");
        PublishStatus = OpportunityPublishStatus.Archived;
        Touch();
    }

    public void ReserveSlot()
    {
        if (PublishStatus != OpportunityPublishStatus.Published)
            throw new InvalidStateException("Only published opportunities accept volunteers.");
        if (StartUtc <= DateTime.UtcNow)
            throw new InvalidStateException("This opportunity has already started.");
        if (HeldCount >= Capacity)
            throw new CapacityExceededException("This opportunity is at capacity.");
        HeldCount++;
        Touch();
    }

    public void ReleaseSlot()
    {
        if (HeldCount <= 0) return;
        HeldCount--;
        Touch();
    }

    public void MarkAssigned() { Require(VolunteerTaskStatus.Open, "assigned"); Status = VolunteerTaskStatus.Assigned; Touch(); }
    public void MarkAccepted() { Require(VolunteerTaskStatus.Assigned, "accepted"); Status = VolunteerTaskStatus.Accepted; Touch(); }
    public void Reopen() { Require(VolunteerTaskStatus.Assigned, "reopened"); Status = VolunteerTaskStatus.Open; Touch(); }
    public void Complete() { Require(VolunteerTaskStatus.Accepted, "completed"); Status = VolunteerTaskStatus.Completed; Touch(); }

    public void Cancel()
    {
        if (Status is VolunteerTaskStatus.Completed or VolunteerTaskStatus.Cancelled)
            throw new InvalidStateException($"A {Status} task cannot be cancelled.");
        Status = VolunteerTaskStatus.Cancelled;
        Touch();
    }

    public bool VolunteerHasRequiredSkills(Volunteer volunteer)
    {
        var required = _requiredSkills.Select(s => s.SkillId).ToList();
        if (required.Count == 0 && RequiredSkillId is null) return true;
        if (required.Count == 0 && RequiredSkillId is { } single)
            return volunteer.Skills.Any(s => s.SkillId == single);
        return required.All(rid => volunteer.Skills.Any(s => s.SkillId == rid));
    }

    private void Require(VolunteerTaskStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidStateException($"Task cannot be {action} while it is {Status} (expected {expected}).");
    }
}