using System.ComponentModel.DataAnnotations;
using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Domain.Volunteers;

namespace Elysium.Operations.Application.Volunteers;

public record SkillDto(Guid Id, string Name, string? Description);
public record CreateSkillRequest([Required, StringLength(100)] string Name, [StringLength(500)] string? Description);

public record VolunteerMeStatusDto(bool HasProfile, string? VerificationStatus);

public record RegisterVolunteerRequest(
    [Required, StringLength(200)] string FullName,
    [Phone, StringLength(30)] string? Phone,
    [EmailAddress, StringLength(256)] string? Email,
    [StringLength(200)] string? Area,
    [StringLength(2000)] string? Experience,
    [StringLength(2000)] string? PreferredCategories,
    [StringLength(200)] string? EmergencyContactName,
    [Phone, StringLength(30)] string? EmergencyContactPhone,
    [StringLength(4000)] string? AdditionalInfo);

public record UpdateVolunteerRequest(
    [Required, StringLength(200)] string FullName,
    [Phone, StringLength(30)] string? Phone,
    [StringLength(200)] string? Area,
    [StringLength(2000)] string? Experience,
    [StringLength(2000)] string? PreferredCategories,
    [StringLength(200)] string? EmergencyContactName,
    [Phone, StringLength(30)] string? EmergencyContactPhone,
    [StringLength(4000)] string? AdditionalInfo);

public record AddSkillRequest(Guid SkillId);
public record AvailabilityRequest(DateTime FromUtc, DateTime ToUtc);
public record ReasonRequest([Required, StringLength(500)] string Reason);

public record VolunteerSkillDto(Guid SkillId, string Name);
public record AvailabilityDto(Guid Id, DateTime FromUtc, DateTime ToUtc);

/// <summary>Full profile - only for the owner and volunteer managers.</summary>
public record VolunteerDto(
    Guid Id, Guid UserId, string FullName, string? Email, string? Phone, string VerificationStatus, DateTime? VerifiedAtUtc,
    string? Area, string? Experience, string? PreferredCategories,
    string? EmergencyContactName, string? EmergencyContactPhone, string? AdditionalInfo,
    Guid? ReviewedByUserId,
    IReadOnlyList<VolunteerSkillDto> Skills, IReadOnlyList<AvailabilityDto> Availability);

/// <summary>List view - phone is masked.</summary>
public record VolunteerSummaryDto(
    Guid Id, string FullName, string? Email, string? MaskedPhone, string VerificationStatus, IReadOnlyList<string> Skills);

/// <summary>Minimal view for assignment screens - no contact details.</summary>
public record EligibleVolunteerDto(Guid Id, string FullName, IReadOnlyList<string> Skills);

public class VolunteerQuery
{
    public string? Search { get; set; }
    public VerificationStatus? Status { get; set; }
    public Guid? SkillId { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}

public class EligibleVolunteerQuery
{
    public Guid? SkillId { get; set; }
    public DateTime FromUtc { get; set; }
    public DateTime ToUtc { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}