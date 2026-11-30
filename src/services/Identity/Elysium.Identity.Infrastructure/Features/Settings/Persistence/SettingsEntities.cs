namespace Elysium.Identity.Infrastructure.Features.Settings.Persistence;

public sealed class UserProfileSettings
{
    public string UserId { get; set; } = string.Empty;

    public string? ContactEmail { get; set; }

    public string PreferredLanguage { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}

public sealed class UserDisplayPreferences
{
    public string UserId { get; set; } = string.Empty;

    public string Theme { get; set; } = string.Empty;

    public string TimeZone { get; set; } = string.Empty;

    public string DateFormat { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}

/// <summary>Read-only view of AspNetUsers so the new tables can declare foreign keys. Excluded from migrations.</summary>
public sealed class SettingsUserReference
{
    public string Id { get; set; } = string.Empty;
}

/// <summary>Projection of the existing RefreshTokens table. Excluded from migrations; owned by IdentityDbContext.</summary>
public sealed class SettingsRefreshTokenRecord
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public Guid FamilyId { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset ExpiresAtUtc { get; set; }

    public DateTimeOffset? RevokedAtUtc { get; set; }

    public string SecurityStamp { get; set; } = string.Empty;
}
