using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Shelters;

public enum AllocationStatus { Active = 0, Released = 1 }

/// <summary>A group of people placed in a shelter. Releasing it frees the capacity again.</summary>
public class ShelterAllocation : Entity
{
    private ShelterAllocation() { } // EF Core

    public ShelterAllocation(Guid shelterId, int people, Guid? assistanceRequestId, Guid allocatedByUserId)
    {
        if (people <= 0) throw new DomainException("Number of people must be positive.");
        ShelterId = shelterId;
        People = people;
        AssistanceRequestId = assistanceRequestId;
        AllocatedByUserId = allocatedByUserId;
    }

    public Guid ShelterId { get; private set; }
    public int People { get; private set; }

    /// <summary>Reference only - the assistance request is owned by the Assistance service.</summary>
    public Guid? AssistanceRequestId { get; private set; }

    public AllocationStatus Status { get; private set; } = AllocationStatus.Active;
    public Guid AllocatedByUserId { get; private set; }
    public DateTime AllocatedAtUtc { get; private set; } = DateTime.UtcNow;
    public Guid? ReleasedByUserId { get; private set; }
    public DateTime? ReleasedAtUtc { get; private set; }

    public void Release(Guid userId)
    {
        if (Status != AllocationStatus.Active) throw new InvalidStateException("Allocation is already released.");
        Status = AllocationStatus.Released;
        ReleasedByUserId = userId;
        ReleasedAtUtc = DateTime.UtcNow;
        Touch();
    }
}
