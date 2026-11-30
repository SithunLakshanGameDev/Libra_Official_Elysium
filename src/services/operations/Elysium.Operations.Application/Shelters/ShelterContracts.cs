using System.ComponentModel.DataAnnotations;
using Elysium.Operations.Domain.Shelters;

namespace Elysium.Operations.Application.Shelters;

public record FacilityRequest(
    [EnumDataType(typeof(FacilityType))] FacilityType Type,
    [StringLength(500)] string? Notes,
    bool IsAccessible);

public record CreateShelterRequest(
    [Required, StringLength(200)] string Name,
    [StringLength(500)] string? Address,
    [Range(-90, 90)] double? Latitude,
    [Range(-180, 180)] double? Longitude,
    [Range(0, 100000)] int Capacity,
    Guid? CrisisEventId,
    [StringLength(50)] string? Type,
    [StringLength(30)] string? ContactPhone,
    [StringLength(256)] string? ContactEmail,
    [StringLength(2000)] string? AccessibilityNotes,
    List<FacilityRequest>? Facilities);

public record UpdateShelterRequest(
    [Required, StringLength(200)] string Name,
    [StringLength(500)] string? Address,
    [Range(-90, 90)] double? Latitude,
    [Range(-180, 180)] double? Longitude,
    [StringLength(50)] string? Type,
    [StringLength(30)] string? ContactPhone,
    [StringLength(256)] string? ContactEmail,
    [StringLength(2000)] string? AccessibilityNotes);

public record ChangeCapacityRequest([Range(0, 100000)] int Capacity);

public record OccupancyChangeRequest([Range(1, 100000)] int People);

public record FacilityDto(Guid Id, string Type, string? Notes, bool IsAccessible);

public record PublicShelterDto(
    Guid Id, string Name, string Address, double? Latitude, double? Longitude,
    int Capacity, int Occupancy, int AvailableSpaces, string Status,
    bool HasAccessibleFacilities);

public record ShelterDto(
    Guid Id, string Name, string Address, double? Latitude, double? Longitude,
    int Capacity, int Occupancy, int AvailableSpaces, string Status,
    Guid? CrisisEventId, string? Type, string? ContactPhone, string? ContactEmail, string? AccessibilityNotes,
    bool HasAccessibleFacilities, IReadOnlyList<FacilityDto> Facilities);

public record AssignShelterAdministratorRequest([Required] Guid UserId);

public record ShelterAdministratorDto(
    Guid AssignmentId, Guid ShelterId, Guid UserId, Guid AssignedByUserId,
    DateTime AssignedAtUtc, DateTime? RemovedAtUtc, bool IsActive);

public record ShelterChangeDto(Guid Id, string ChangeType, string Details, Guid ChangedByUserId, DateTime ChangedAtUtc);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public class PublicShelterQuery
{
    public string? Search { get; set; }
    public ShelterStatus? Status { get; set; }
    public bool OnlyWithAvailability { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 50;
}

public class ShelterQuery
{
    public string? Search { get; set; }
    public ShelterStatus? Status { get; set; }
    public Guid? CrisisEventId { get; set; }
    public bool OnlyWithAvailability { get; set; }
    [Range(0, 100000)] public int? MinAvailableSpaces { get; set; }
    public FacilityType? FacilityType { get; set; }
    public bool AccessibleOnly { get; set; }
    /// <summary>"name" (default) or "availability".</summary>
    public string SortBy { get; set; } = "name";
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}
