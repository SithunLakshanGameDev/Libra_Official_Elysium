using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Authentication;

public sealed class CreateInvitationRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string FullName { get; init; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string RoleName { get; init; } = string.Empty;

    [Required]
    [MinLength(3)]
    [MaxLength(500)]
    public string Reason { get; init; } = string.Empty;
}

public sealed class CreateInvitationResponse
{
    public required string InvitationToken { get; init; }
    public required string Email { get; init; }
    public required string RoleName { get; init; }
    public required DateTimeOffset ExpiresAtUtc { get; init; }
}

public sealed class AcceptInvitationRequest
{
    [Required]
    [MaxLength(256)]
    public string InvitationToken { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public string Password { get; init; } = string.Empty;

    [MaxLength(200)]
    public string? FullName { get; init; }
}
