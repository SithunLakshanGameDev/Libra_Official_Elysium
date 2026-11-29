using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Tests.Features.Settings;

/// <summary>
/// SQLite equivalent of the AddUserSettings migration. The SQL Server migration itself is exercised by
/// SettingsSqlIntegrationTests; AspNetUsers and RefreshTokens come from IdentityDbContext.EnsureCreated.
/// </summary>
internal static class SqliteSettingsSchema
{
    public static Task CreateAsync(SettingsDbContext db) =>
        db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE "UserProfileSettings" (
                "UserId" TEXT NOT NULL CONSTRAINT "PK_UserProfileSettings" PRIMARY KEY,
                "ContactEmail" TEXT NULL,
                "PreferredLanguage" TEXT NOT NULL,
                "UpdatedAtUtc" TEXT NOT NULL,
                CONSTRAINT "FK_UserProfileSettings_AspNetUsers_UserId" FOREIGN KEY ("UserId")
                    REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );
            CREATE TABLE "UserDisplayPreferences" (
                "UserId" TEXT NOT NULL CONSTRAINT "PK_UserDisplayPreferences" PRIMARY KEY,
                "Theme" TEXT NOT NULL,
                "TimeZone" TEXT NOT NULL,
                "DateFormat" TEXT NOT NULL,
                "UpdatedAtUtc" TEXT NOT NULL,
                CONSTRAINT "FK_UserDisplayPreferences_AspNetUsers_UserId" FOREIGN KEY ("UserId")
                    REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
            );
            """);
}
