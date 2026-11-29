using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Shelters;

public enum ShelterChangeType
{
    Created, DetailsUpdated, CapacityChanged, Opened, Closed,
    CheckIn, CheckOut, FacilityAdded, FacilityRemoved,
    AdministratorAssigned, AdministratorRemoved
}

/// <summary>Append-only record of an important shelter change (who, what, when).</summary>
public class ShelterChangeLog : Entity
{
    private ShelterChangeLog() { } // EF Core

    public ShelterChangeLog(Guid shelterId, ShelterChangeType type, string details, Guid changedByUserId)
    {
        ShelterId = shelterId;
        ChangeType = type;
        Details = details;
        ChangedByUserId = changedByUserId;
    }

    public Guid ShelterId { get; private set; }
    public ShelterChangeType ChangeType { get; private set; }
    public string Details { get; private set; } = string.Empty;
    public Guid ChangedByUserId { get; private set; }
}
