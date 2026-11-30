using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum VerificationStatus
{
    Pending = 0,
    UnderReview = 1,
    Verified = 2,
    Rejected = 3,
    Suspended = 4
}

public class Volunteer : Entity
{
    private readonly List<VolunteerSkill> _skills = [];
    private readonly List<VolunteerAvailability> _availability = [];

    private Volunteer() { } // EF Core

    public Volunteer(
        Guid userId,
        string fullName,
        string? phone,
        string? email = null,
        string? area = null,
        string? experience = null,
        string? preferredCategories = null,
        string? emergencyContactName = null,
        string? emergencyContactPhone = null,
        string? additionalInfo = null)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Volunteer name is required.");
        UserId = userId;
        FullName = fullName.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        Area = string.IsNullOrWhiteSpace(area) ? null : area.Trim();
        Experience = string.IsNullOrWhiteSpace(experience) ? null : experience.Trim();
        PreferredCategories = string.IsNullOrWhiteSpace(preferredCategories) ? null : preferredCategories.Trim();
        EmergencyContactName = string.IsNullOrWhiteSpace(emergencyContactName) ? null : emergencyContactName.Trim();
        EmergencyContactPhone = string.IsNullOrWhiteSpace(emergencyContactPhone) ? null : emergencyContactPhone.Trim();
        AdditionalInfo = string.IsNullOrWhiteSpace(additionalInfo) ? null : additionalInfo.Trim();
    }

    /// <summary>Reference only - identity is owned by the Identity service.</summary>
    public Guid UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }

    /// <summary>Sensitive. Only the owner and volunteer managers may read it in full.</summary>
    public string? Phone { get; private set; }

    public string? Area { get; private set; }
    public string? Experience { get; private set; }

    /// <summary>JSON array or comma-separated category labels.</summary>
    public string? PreferredCategories { get; private set; }

    public string? EmergencyContactName { get; private set; }
    public string? EmergencyContactPhone { get; private set; }
    public string? AdditionalInfo { get; private set; }

    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.Pending;
    public Guid? VerifiedByUserId { get; private set; }
    public Guid? ReviewedByUserId { get; private set; }
    public DateTime? VerifiedAtUtc { get; private set; }
    public string? VerificationNote { get; private set; }

    public IReadOnlyCollection<VolunteerSkill> Skills => _skills;
    public IReadOnlyCollection<VolunteerAvailability> Availability => _availability;

    public void UpdateProfile(
        string fullName,
        string? phone,
        string? area = null,
        string? experience = null,
        string? preferredCategories = null,
        string? emergencyContactName = null,
        string? emergencyContactPhone = null,
        string? additionalInfo = null)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Volunteer name is required.");
        FullName = fullName.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Area = string.IsNullOrWhiteSpace(area) ? null : area.Trim();
        Experience = string.IsNullOrWhiteSpace(experience) ? null : experience.Trim();
        PreferredCategories = string.IsNullOrWhiteSpace(preferredCategories) ? null : preferredCategories.Trim();
        EmergencyContactName = string.IsNullOrWhiteSpace(emergencyContactName) ? null : emergencyContactName.Trim();
        EmergencyContactPhone = string.IsNullOrWhiteSpace(emergencyContactPhone) ? null : emergencyContactPhone.Trim();
        AdditionalInfo = string.IsNullOrWhiteSpace(additionalInfo) ? null : additionalInfo.Trim();
        Touch();
    }

    public void SetEmail(string? email) =>
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

    public void SubmitForReview()
    {
        if (VerificationStatus is not (VerificationStatus.Pending or VerificationStatus.Rejected))
            throw new InvalidStateException($"A {VerificationStatus} volunteer cannot be submitted for review.");
        VerificationStatus = VerificationStatus.UnderReview;
        VerificationNote = null;
        Touch();
    }

    public void MarkUnderReview(Guid byUserId)
    {
        if (VerificationStatus is not (VerificationStatus.Pending or VerificationStatus.Rejected))
            throw new InvalidStateException($"A {VerificationStatus} volunteer cannot be placed under review.");
        VerificationStatus = VerificationStatus.UnderReview;
        ReviewedByUserId = byUserId;
        Touch();
    }

    public void Verify(Guid byUserId)
    {
        if (VerificationStatus is VerificationStatus.Verified or VerificationStatus.Rejected or VerificationStatus.Suspended)
            throw new InvalidStateException($"A {VerificationStatus} volunteer cannot be verified.");
        VerificationStatus = VerificationStatus.Verified;
        VerifiedByUserId = byUserId;
        ReviewedByUserId ??= byUserId;
        VerifiedAtUtc = DateTime.UtcNow;
        VerificationNote = null;
        Touch();
    }

    public void Reject(Guid byUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("A reason is required.");
        if (VerificationStatus is not (VerificationStatus.Pending or VerificationStatus.UnderReview))
            throw new InvalidStateException("Only pending or under-review volunteers can be rejected.");
        VerificationStatus = VerificationStatus.Rejected;
        VerifiedByUserId = byUserId;
        ReviewedByUserId = byUserId;
        VerifiedAtUtc = DateTime.UtcNow;
        VerificationNote = reason.Trim();
        Touch();
    }

    public void Suspend(Guid byUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("A reason is required.");
        if (VerificationStatus != VerificationStatus.Verified)
            throw new InvalidStateException("Only verified volunteers can be suspended.");
        VerificationStatus = VerificationStatus.Suspended;
        VerifiedByUserId = byUserId;
        VerifiedAtUtc = DateTime.UtcNow;
        VerificationNote = reason.Trim();
        Touch();
    }

    public void AddSkill(Guid skillId)
    {
        if (_skills.Any(s => s.SkillId == skillId)) throw new DomainException("Volunteer already has this skill.");
        _skills.Add(new VolunteerSkill(Id, skillId));
        Touch();
    }

    public bool RemoveSkill(Guid skillId)
    {
        var s = _skills.FirstOrDefault(x => x.SkillId == skillId);
        if (s is null) return false;
        _skills.Remove(s);
        Touch();
        return true;
    }

    public VolunteerAvailability AddAvailability(DateTime fromUtc, DateTime toUtc)
    {
        if (toUtc <= fromUtc) throw new DomainException("Availability end must be after start.");
        if (_availability.Any(a => a.FromUtc < toUtc && a.ToUtc > fromUtc))
            throw new DomainException("Availability slot overlaps an existing slot.");
        var slot = new VolunteerAvailability(Id, fromUtc, toUtc);
        _availability.Add(slot);
        Touch();
        return slot;
    }

    public bool RemoveAvailability(Guid slotId)
    {
        var slot = _availability.FirstOrDefault(x => x.Id == slotId);
        if (slot is null) return false;
        _availability.Remove(slot);
        Touch();
        return true;
    }

    /// <summary>Touches the row so concurrent assignments of the same volunteer conflict on the rowversion.</summary>
    public void RegisterCommitment() => Touch();
}

public class VolunteerSkill : Entity
{
    private VolunteerSkill() { }
    public VolunteerSkill(Guid volunteerId, Guid skillId) { VolunteerId = volunteerId; SkillId = skillId; }

    public Guid VolunteerId { get; private set; }
    public Guid SkillId { get; private set; }
    public Skill? Skill { get; private set; }
}

public class VolunteerAvailability : Entity
{
    private VolunteerAvailability() { }
    public VolunteerAvailability(Guid volunteerId, DateTime fromUtc, DateTime toUtc)
    { VolunteerId = volunteerId; FromUtc = fromUtc; ToUtc = toUtc; }

    public Guid VolunteerId { get; private set; }
    public DateTime FromUtc { get; private set; }
    public DateTime ToUtc { get; private set; }
}