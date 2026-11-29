using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Features.Settings.Persistence;

/// <summary>
/// Feature-scoped context for user settings (ADR-006). Shares the Identity database but keeps its own
/// migrations history table; existing tables are mapped read-only and excluded from its migrations.
/// </summary>
public sealed class SettingsDbContext : DbContext
{
    public const string MigrationsHistoryTable = "__EFMigrationsHistory_Settings";

    public SettingsDbContext(DbContextOptions<SettingsDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfileSettings> UserProfileSettings => Set<UserProfileSettings>();

    public DbSet<UserDisplayPreferences> UserDisplayPreferences => Set<UserDisplayPreferences>();

    public DbSet<SettingsRefreshTokenRecord> RefreshTokens => Set<SettingsRefreshTokenRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SettingsUserReference>(user =>
        {
            user.ToTable("AspNetUsers", table => table.ExcludeFromMigrations());
            user.HasKey(x => x.Id);
            user.Property(x => x.Id).HasMaxLength(128);
        });

        modelBuilder.Entity<SettingsRefreshTokenRecord>(token =>
        {
            token.ToTable("RefreshTokens", table => table.ExcludeFromMigrations());
            token.HasKey(x => x.Id);
            token.Property(x => x.UserId).HasMaxLength(128).IsRequired();
            token.Property(x => x.SecurityStamp).HasMaxLength(256).IsRequired();
        });

        modelBuilder.Entity<UserProfileSettings>(profile =>
        {
            profile.ToTable("UserProfileSettings");
            profile.HasKey(x => x.UserId);
            profile.Property(x => x.UserId).HasMaxLength(128);
            profile.Property(x => x.ContactEmail).HasMaxLength(256);
            profile.Property(x => x.PreferredLanguage).HasMaxLength(10).IsRequired();
            profile.Property(x => x.UpdatedAtUtc).IsRequired();
            profile.HasOne<SettingsUserReference>()
                .WithOne()
                .HasForeignKey<UserProfileSettings>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserDisplayPreferences>(preferences =>
        {
            preferences.ToTable("UserDisplayPreferences");
            preferences.HasKey(x => x.UserId);
            preferences.Property(x => x.UserId).HasMaxLength(128);
            preferences.Property(x => x.Theme).HasMaxLength(10).IsRequired();
            preferences.Property(x => x.TimeZone).HasMaxLength(64).IsRequired();
            preferences.Property(x => x.DateFormat).HasMaxLength(20).IsRequired();
            preferences.Property(x => x.UpdatedAtUtc).IsRequired();
            preferences.HasOne<SettingsUserReference>()
                .WithOne()
                .HasForeignKey<UserDisplayPreferences>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
