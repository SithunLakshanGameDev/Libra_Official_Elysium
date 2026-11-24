using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Users;

public sealed class ChangeUserRoleRequest
{
    [Required]
    [StringLength(100)]
    public string RoleName { get; init; } = string.Empty;

    public required bool Assign { get; init; }

    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Reason { get; init; } = string.Empty;
}