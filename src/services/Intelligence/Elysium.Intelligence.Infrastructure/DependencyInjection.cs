using Elysium.Intelligence.Application.Mapping;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Infrastructure.Persistence;
using Elysium.Intelligence.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Intelligence.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIntelligenceInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Intelligence")
            ?? throw new InvalidOperationException(
                "Connection string 'Intelligence' is not configured.");

        services.AddDbContext<IntelligenceDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddSingleton<RuleBasedRecommendationProvider>();
        services.AddSingleton<IExternalAiProvider, ExternalAiProviderAdapter>();
        services.AddSingleton<IAiRecommendationProvider, FallbackAiRecommendationProvider>();
        services.AddSingleton<INotificationProvider, LocalNotificationProvider>();
        services.AddSingleton<IMappingProvider, OpenStreetMapMappingProvider>();
        services.AddSingleton<IEmailSender, SandboxEmailSender>();
        services.AddSingleton(new EmailDeliveryOptions
        {
            MaxAttempts = ReadInt(configuration, "Notifications:MaxAttempts", 3),
            TimeoutMilliseconds = ReadInt(configuration, "Notifications:TimeoutMilliseconds", 2000)
        });
        services.AddSingleton(sp => new FallbackMappingService(
            sp.GetRequiredService<IMappingProvider>(),
            TimeSpan.FromMilliseconds(ReadInt(configuration, "Mapping:TimeoutMilliseconds", 2000))));
        services.AddScoped<IRecommendationRepository, RecommendationRepository>();
        services.AddScoped<IEmailDeliveryStore, EmailDeliveryStore>();
        services.AddScoped<AdvisoryRecommendationService>();
        services.AddScoped<EmailDeliveryService>();

        return services;
    }

    private static int ReadInt(IConfiguration configuration, string key, int fallback)
    {
        return int.TryParse(configuration[key], out var parsed) ? parsed : fallback;
    }
}
