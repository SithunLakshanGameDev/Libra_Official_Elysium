using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elysium.Identity.Infrastructure.Features.Settings.Persistence;

/// <summary>Used only by `dotnet ef` to scaffold migrations; it never opens a connection.</summary>
public sealed class SettingsDbContextFactory : IDesignTimeDbContextFactory<SettingsDbContext>
{
    public SettingsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SettingsDbContext>()
            .UseSqlServer(
                "Server=localhost;Database=Elysium_Identity_DesignTime;Trusted_Connection=True;TrustServerCertificate=True",
                sql => sql.MigrationsHistoryTable(SettingsDbContext.MigrationsHistoryTable))
            .Options;

        return new SettingsDbContext(options);
    }
}
