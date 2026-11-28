using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Authentication;

public sealed class RefreshTokenRequest
{
    [Required]
    [StringLength(512)]
    public string RefreshToken { get; init; } = string.Empty;
}