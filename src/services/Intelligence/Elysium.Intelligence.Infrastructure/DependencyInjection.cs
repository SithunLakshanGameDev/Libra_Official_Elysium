using Elysium.Intelligence.Application.Integration;
using Elysium.Intelligence.Application.Mapping;
using Elysium.Intelligence.Application.Notifications;
using Elysium.Intelligence.Application.Recommendations;
using Elysium.Intelligence.Application.Weather;
using Elysium.Intelligence.Infrastructure.Messaging;
using Elysium.Intelligence.Infrastructure.Persistence;
using Elysium.Intelligence.Infrastructure.Providers;
using MassTransit;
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

        services.AddMemoryCache();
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
        services.AddScoped<IIntegrationEventStore, IntegrationEventStore>();
        services.AddScoped<AdvisoryRecommendationService>();
        services.AddScoped<EmailDeliveryService>();
        services.AddScoped<IUserNotificationService, UserNotificationService>();
        services.AddScoped<IntegrationEventDispatcher>();
        services.AddSingleton(new WorkflowNotificationOptions(
            configuration["Notifications:WorkflowRecipient"]));

        services.Configure<GeminiOptions>(configuration.GetSection(GeminiOptions.SectionName));
        services.AddHttpClient<IWeatherProvider, OpenMeteoWeatherProvider>(client =>
        {
            client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
            client.Timeout = TimeSpan.FromSeconds(5);
        });
        services.AddHttpClient<GeminiRiskAnalyzer>(client =>
        {
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            client.Timeout = TimeSpan.FromSeconds(20);
        });
        services.AddSingleton<RuleBasedRiskAnalyzer>();
        services.AddScoped<FallbackRiskAnalyzer>();
        services.AddScoped<IRiskAnalyzer>(sp => sp.GetRequiredService<FallbackRiskAnalyzer>());
        services.AddScoped<WeatherRiskService>();

        var rabbitHost = configuration["Messaging:RabbitMq:Host"];
        if (!string.IsNullOrWhiteSpace(rabbitHost))
        {
            var rabbitPort = ReadInt(configuration, "Messaging:RabbitMq:Port", 5672);
            var rabbitUser = configuration["Messaging:RabbitMq:User"];
            var rabbitPassword = configuration["Messaging:RabbitMq:Password"];
            if (string.IsNullOrWhiteSpace(rabbitUser) || string.IsNullOrWhiteSpace(rabbitPassword))
            {
                throw new InvalidOperationException(
                    "Messaging:RabbitMq:User and Messaging:RabbitMq:Password are required when Messaging:RabbitMq:Host is set.");
            }

            services.AddMassTransit(bus =>
            {
                bus.AddConsumer<PublishedOutboxConsumer>();
                bus.AddConsumer<VolunteerAssignedConsumer>();
                bus.UsingRabbitMq((context, rabbit) =>
                {
                    rabbit.Host(new Uri($"rabbitmq://{rabbitHost}:{rabbitPort}/"), host =>
                    {
                        host.Username(rabbitUser);
                        host.Password(rabbitPassword);
                    });

                    rabbit.Message<PublishedOutboxMessage>(message =>
                        message.SetEntityName("Elysium.Assistance.Infrastructure.Messaging:PublishedOutboxMessage"));
                    rabbit.Message<VolunteerAssignedEvent>(message =>
                        message.SetEntityName("Elysium.Operations.Application.Events:VolunteerAssignedEvent"));

                    rabbit.ReceiveEndpoint("intelligence-integration-events", endpoint =>
                    {
                        endpoint.ConfigureConsumer<PublishedOutboxConsumer>(context);
                        endpoint.UseMessageRetry(retry =>
                        {
                            retry.Ignore<PermanentIntegrationException>();
                            retry.Immediate(2);
                        });
                    });
                    rabbit.ReceiveEndpoint("intelligence-volunteer-assigned", endpoint =>
                    {
                        endpoint.ConfigureConsumer<VolunteerAssignedConsumer>(context);
                        endpoint.UseMessageRetry(retry =>
                        {
                            retry.Ignore<PermanentIntegrationException>();
                            retry.Immediate(2);
                        });
                    });
                });
            });
            services.AddScoped<IIntegrationEventPublisher, RabbitIntegrationEventPublisher>();
            services.AddScoped<OutboxDispatchService>();
            services.AddHostedService<OutboxPublisherHostedService>();
        }

        return services;
    }

    private static int ReadInt(IConfiguration configuration, string key, int fallback)
    {
        return int.TryParse(configuration[key], out var parsed) ? parsed : fallback;
    }
}
