using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Elysium.Resources.Infrastructure.Persistence;

public sealed class ResourcesDbContextFactory : IDesignTimeDbContextFactory<ResourcesDbContext>
{
    public ResourcesDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ResourcesDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=Elysium_Resources;User Id=sa;Password=CHANGE_ME_LOCALLY;TrustServerCertificate=True");

        return new ResourcesDbContext(optionsBuilder.Options);
    }
}
