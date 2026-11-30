namespace Elysium.Identity.Domain.Organisations;

public enum OrganisationStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public sealed class Organisation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public OrganisationStatus Status { get; set; } = OrganisationStatus.Approved;
    public string? RequestedByUserId { get; set; }
    public string? ContactEmail { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    public string? ReviewReason { get; set; }
    public string? ReviewedByUserId { get; set; }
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
