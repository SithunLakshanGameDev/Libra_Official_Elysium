using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Users;

public sealed class ChangeAccountStatusRequest
{
    public required bool IsActive { get; init; }

    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Reason { get; init; } = string.Empty;
}