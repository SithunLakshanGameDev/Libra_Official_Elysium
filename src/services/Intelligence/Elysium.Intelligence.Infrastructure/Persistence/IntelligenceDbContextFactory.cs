using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elysium.Intelligence.Infrastructure.Persistence;

public sealed class IntelligenceDbContextFactory : IDesignTimeDbContextFactory<IntelligenceDbContext>
{
    private const string DefaultConnectionString =
        "Server=localhost,1433;Database=Elysium_Intelligence;User Id=sa;Password=CHANGE_ME_LOCALLY;TrustServerCertificate=True";

    public IntelligenceDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Intelligence");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = DefaultConnectionString;
        }

        var optionsBuilder = new DbContextOptionsBuilder<IntelligenceDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new IntelligenceDbContext(optionsBuilder.Options);
    }
}
