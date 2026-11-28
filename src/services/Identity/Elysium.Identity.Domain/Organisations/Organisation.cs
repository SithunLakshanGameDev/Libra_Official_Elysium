namespace Elysium.Identity.Domain.Organisations;

public sealed class Organisation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid Version { get; set; } = Guid.NewGuid();
}

public sealed class Membership
{
    public Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = OrganisationRoles.Member;
    public DateTimeOffset JoinedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

// Organisation roles grant no platform-wide role or permission.
public static class OrganisationRoles
{
    public const string Administrator = "Administrator";
    public const string Member = "Member";
}
