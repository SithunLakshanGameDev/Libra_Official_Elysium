using Elysium.Operations.Domain.Common;

namespace Elysium.Operations.Domain.Shelters;

public class Shelter : Entity
{
    private readonly List<ShelterFacility> _facilities = [];

    private Shelter() { } // EF Core

    public Shelter(string name, string address, double? latitude, double? longitude,
                   int capacity, Guid? crisisEventId = null,
                   string? type = null, string? contactPhone = null,
                   string? contactEmail = null, string? accessibilityNotes = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Shelter name is required.");
        if (capacity < 0) throw new DomainException("Capacity cannot be negative.");
        Name = name.Trim();
        Address = address?.Trim() ?? string.Empty;
        Latitude = latitude;
        Longitude = longitude;
        Capacity = capacity;
        CrisisEventId = crisisEventId;
        Type = type?.Trim();
        ContactPhone = contactPhone?.Trim();
        ContactEmail = contactEmail?.Trim();
        AccessibilityNotes = accessibilityNotes?.Trim();
        Status = ShelterStatus.Planned;
    }

    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string? Type { get; private set; }
    public string? ContactPhone { get; private set; }
    public string? ContactEmail { get; private set; }
    public string? AccessibilityNotes { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public int Capacity { get; private set; }
    public int Occupancy { get; private set; }
    public ShelterStatus Status { get; private set; }

    /// <summary>Reference only - the crisis event is owned by the Assistance service.</summary>
    public Guid? CrisisEventId { get; private set; }

    public IReadOnlyCollection<ShelterFacility> Facilities => _facilities;
    public int AvailableSpaces => Capacity - Occupancy;

    public void Open()
    {
        if (Status == ShelterStatus.Closed || Status == ShelterStatus.Planned)
            Status = ShelterStatus.Open;
        RefreshStatus();
        Touch();
    }

    public void Close() { Status = ShelterStatus.Closed; Touch(); }

    public void ChangeCapacity(int newCapacity)
    {
        if (newCapacity < 0) throw new DomainException("Capacity cannot be negative.");
        if (newCapacity < Occupancy) throw new DomainException("Capacity cannot be lower than current occupancy.");
        Capacity = newCapacity;
        RefreshStatus();
        Touch();
    }

    public void CheckIn(int people)
    {
        if (people <= 0) throw new DomainException("Number of people must be positive.");
        if (Status is ShelterStatus.Closed or ShelterStatus.Planned)
            throw new InvalidStateException("Shelter is not open.");
        if (Occupancy + people > Capacity) throw new CapacityExceededException("Occupancy cannot exceed capacity.");
        Occupancy += people;
        RefreshStatus();
        Touch();
    }

    public void CheckOut(int people)
    {
        if (people <= 0) throw new DomainException("Number of people must be positive.");
        if (people > Occupancy) throw new DomainException("Cannot check out more people than present.");
        Occupancy -= people;
        RefreshStatus();
        Touch();
    }

    public void UpdateCatalog(string name, string address, double? latitude, double? longitude,
        string? type, string? contactPhone, string? contactEmail, string? accessibilityNotes)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Shelter name is required.");
        Name = name.Trim();
        Address = address?.Trim() ?? string.Empty;
        Latitude = latitude;
        Longitude = longitude;
        Type = type?.Trim();
        ContactPhone = contactPhone?.Trim();
        ContactEmail = contactEmail?.Trim();
        AccessibilityNotes = accessibilityNotes?.Trim();
        Touch();
    }

    /// <summary>Backward-compatible alias for catalog updates without contact fields.</summary>
    public void UpdateDetails(string name, string address, double? latitude, double? longitude) =>
        UpdateCatalog(name, address, latitude, longitude, Type, ContactPhone, ContactEmail, AccessibilityNotes);

    public void AddFacility(ShelterFacility facility) { _facilities.Add(facility); Touch(); }

    public ShelterFacility? RemoveFacility(Guid facilityId)
    {
        var f = _facilities.FirstOrDefault(x => x.Id == facilityId);
        if (f is null) return null;
        _facilities.Remove(f);
        Touch();
        return f;
    }

    private void RefreshStatus()
    {
        if (Status is ShelterStatus.Open or ShelterStatus.Full)
            Status = Occupancy >= Capacity ? ShelterStatus.Full : ShelterStatus.Open;
    }
}
