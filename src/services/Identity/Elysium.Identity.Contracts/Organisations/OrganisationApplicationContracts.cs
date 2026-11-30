using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Organisations;

public sealed class ApplyOrganisationRequest
{
    [Required]
    [MinLength(2)]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string ContactEmail { get; init; } = string.Empty;

    [Required]
    [MinLength(20)]
    [MaxLength(2000)]
    public string Description { get; init; } = string.Empty;
}

public sealed class ReviewOrganisationApplicationRequest
{
    [Required]
    public bool Approve { get; init; }

    [Required]
    [MinLength(3)]
    [MaxLength(500)]
    public string Reason { get; init; } = string.Empty;
}
