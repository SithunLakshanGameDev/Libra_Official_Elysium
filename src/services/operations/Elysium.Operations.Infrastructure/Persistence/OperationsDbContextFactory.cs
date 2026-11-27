using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elysium.Operations.Infrastructure.Persistence;

// Design-time only. Used by `dotnet ef migrations add`.
public class OperationsDbContextFactory : IDesignTimeDbContextFactory<OperationsDbContext>
{
    public OperationsDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__OperationsDb")
                 ?? "Server=localhost,1433;Database=Elysium_Operations;User Id=sa;Password=Your_strong_Passw0rd;TrustServerCertificate=True";
        var opts = new DbContextOptionsBuilder<OperationsDbContext>()
            .UseSqlServer(cs, s => s.MigrationsHistoryTable("__EFMigrationsHistory", OperationsDbContext.Schema))
            .Options;
        return new OperationsDbContext(opts);
    }
}
