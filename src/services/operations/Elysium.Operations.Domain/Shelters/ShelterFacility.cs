using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Shelters;

public enum FacilityType { Water, Food, Medical, Sanitation, Power, Accessibility, Childcare, Other }

public class ShelterFacility : Entity
{
    private ShelterFacility() { } // EF Core

    public ShelterFacility(Guid shelterId, FacilityType type, string? notes = null, bool isAccessible = false)
    {
        ShelterId = shelterId;
        Type = type;
        Notes = notes;
        IsAccessible = isAccessible;
    }

    public Guid ShelterId { get; private set; }
    public FacilityType Type { get; private set; }
    public string? Notes { get; private set; }
    public bool IsAccessible { get; private set; }
}
