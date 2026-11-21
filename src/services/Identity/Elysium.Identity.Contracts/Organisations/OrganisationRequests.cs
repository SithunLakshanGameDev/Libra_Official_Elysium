using System.ComponentModel.DataAnnotations;

namespace Elysium.Identity.Contracts.Organisations;

public sealed class CreateOrganisationRequest
{
    [Required, StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(128)]
    public string AdministratorUserId { get; set; } = string.Empty;
    [Required, StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}

public sealed class SetMembershipRequest
{
    [Required, RegularExpression("^(Administrator|Member)$")]
    public string Role { get; set; } = string.Empty;
    [Required, StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}

public sealed class RemoveMembershipRequest
{
    [Required, StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}
