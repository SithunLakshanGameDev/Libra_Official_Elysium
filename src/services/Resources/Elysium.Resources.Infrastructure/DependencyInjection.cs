using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Infrastructure.Messaging;
using Elysium.Resources.Infrastructure.Persistence;
using MassTransit;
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
        {
            if (connectionString.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)
                || connectionString.Contains("DataSource=", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseSqlServer(connectionString);
            }
        });

        services.AddScoped<IResourcesDbContext>(sp => sp.GetRequiredService<ResourcesDbContext>());

        services.AddMassTransit(config =>
        {
            config.AddConsumer<ResourceAllocationRequestedConsumer>();

            config.UsingInMemory((context, cfg) =>
            {
                cfg.ConfigureEndpoints(context);

                cfg.UseMessageRetry(r => r.Immediate(3));
            });
        });

        return services;
    }
}