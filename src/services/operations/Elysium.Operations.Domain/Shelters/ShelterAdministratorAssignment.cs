using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Shelters;

public class ShelterAdministratorAssignment : Entity
{
    private ShelterAdministratorAssignment() { } // EF Core

    public ShelterAdministratorAssignment(Guid shelterId, Guid userId, Guid assignedByUserId)
    {
        if (shelterId == Guid.Empty) throw new DomainException("Shelter id is required.");
        if (userId == Guid.Empty) throw new DomainException("User id is required.");
        if (assignedByUserId == Guid.Empty) throw new DomainException("Assigned-by user id is required.");
        ShelterId = shelterId;
        UserId = userId;
        AssignedByUserId = assignedByUserId;
        AssignedAtUtc = DateTime.UtcNow;
    }

    public Guid ShelterId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid AssignedByUserId { get; private set; }
    public DateTime AssignedAtUtc { get; private set; }
    public DateTime? RemovedAtUtc { get; private set; }

    public bool IsActive => RemovedAtUtc is null;

    public void Remove()
    {
        if (RemovedAtUtc is not null)
            throw new InvalidStateException("This shelter administrator assignment is already removed.");
        RemovedAtUtc = DateTime.UtcNow;
        Touch();
    }
}