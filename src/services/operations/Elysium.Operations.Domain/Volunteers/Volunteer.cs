using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Volunteers;

public enum VerificationStatus { Pending = 0, Verified = 1, Rejected = 2, Suspended = 3 }

public class Volunteer : Entity
{
    private readonly List<VolunteerSkill> _skills = [];
    private readonly List<VolunteerAvailability> _availability = [];

    private Volunteer() { } // EF Core

    public Volunteer(Guid userId, string fullName, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Volunteer name is required.");
        UserId = userId;
        FullName = fullName.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
    }

    /// <summary>Reference only - identity is owned by the Identity service.</summary>
    public Guid UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;

    /// <summary>Sensitive. Only the owner and volunteer managers may read it in full.</summary>
    public string? Phone { get; private set; }

    public VerificationStatus VerificationStatus { get; private set; } = VerificationStatus.Pending;
    public Guid? VerifiedByUserId { get; private set; }
    public DateTime? VerifiedAtUtc { get; private set; }
    public string? VerificationNote { get; private set; }

    public IReadOnlyCollection<VolunteerSkill> Skills => _skills;
    public IReadOnlyCollection<VolunteerAvailability> Availability => _availability;

    public void UpdateProfile(string fullName, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Volunteer name is required.");
        FullName = fullName.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Touch();
    }

    public void Verify(Guid byUserId)
    {
        if (VerificationStatus is VerificationStatus.Verified or VerificationStatus.Rejected)
            throw new InvalidStateException($"A {VerificationStatus} volunteer cannot be verified.");
        VerificationStatus = VerificationStatus.Verified;
        VerifiedByUserId = byUserId;
        VerifiedAtUtc = DateTime.UtcNow;
        VerificationNote = null;
        Touch();
    }

    public void Reject(Guid byUserId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new DomainException("A reason is required.");
        if (VerificationStatus != VerificationStatus.Pending)
            throw new InvalidStateException("Only pending volunteers can be rejected.");
        VerificationStatus = VerificationStatus.Rejected;
        VerifiedByUserId = byUserId;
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
