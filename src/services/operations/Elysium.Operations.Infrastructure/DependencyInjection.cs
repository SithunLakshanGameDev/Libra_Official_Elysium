using Elysium.Operations.Application;
using Elysium.Operations.Application.Events;
using Elysium.Operations.Infrastructure.Messaging;
using Elysium.Operations.Infrastructure.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Operations.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOperationsInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("OperationsDb");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("ConnectionStrings:OperationsDb is not configured.");

        services.AddDbContext<OperationsDbContext>(o =>
            o.UseSqlServer(cs, sql =>
            {
                sql.MigrationsHistoryTable("__EFMigrationsHistory", OperationsDbContext.Schema);
                sql.EnableRetryOnFailure(3);
            }));
        services.AddScoped<IOperationsDbContext>(sp => sp.GetRequiredService<OperationsDbContext>());

        var rabbitHost = config["RabbitMq:Host"];
        if (!string.IsNullOrWhiteSpace(rabbitHost))
        {
            services.AddMassTransit(x => x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(rabbitHost, "/", h =>
                {
                    h.Username(config["RabbitMq:Username"] ?? "guest");
                    h.Password(config["RabbitMq:Password"] ?? "guest");
                });
                cfg.ConfigureEndpoints(ctx);
            }));
            services.AddScoped<IEventPublisher, MassTransitEventPublisher>();
        }
        else
        {
            services.AddSingleton<IEventPublisher, LoggingEventPublisher>();
        }

        return services;
    }
}
