using Elysium.Resources.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Resources.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddResourcesInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Resources")
            ?? throw new InvalidOperationException(
                "Connection string 'Resources' is not configured.");

        services.AddDbContext<ResourcesDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
