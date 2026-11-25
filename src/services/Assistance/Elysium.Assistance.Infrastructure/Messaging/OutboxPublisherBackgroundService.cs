using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Elysium.Assistance.Infrastructure.Messaging;

public sealed class
    OutboxPublisherBackgroundService
    : BackgroundService
{
    private readonly IServiceScopeFactory
        _scopeFactory;

    private readonly ILogger<OutboxPublisherBackgroundService>
        _logger;

    private readonly OutboxPublisherOptions
        _options;

    public OutboxPublisherBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<OutboxPublisherOptions>options,
        ILogger<OutboxPublisherBackgroundService>logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {await PublishPendingMessagesAsync(stoppingToken);}

            catch (Exception exception){ _logger.LogError( exception,"Outbox publication failed.");}

            await Task.Delay(TimeSpan.FromSeconds( _options.PollSeconds),stoppingToken);
        }
    }

    private async Task PublishPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var repository = scope.ServiceProvider.GetRequiredService<IAssistanceRequestRepository>();

        var publisher = scope.ServiceProvider.GetRequiredService<IOutboxPublisher>();

        var messages = await repository.GetPendingOutboxMessagesAsync( _options.BatchSize,cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await publisher.PublishAsync(message,cancellationToken);

                message.MarkPublished(DateTime.UtcNow);
            }
            catch (Exception exception)
            {
                message.RecordFailure(exception.Message);

                _logger.LogError(exception,"Failed to publish outbox event {EventId}",message.EventId);
            }

            repository.UpdateOutboxMessage(message);
        }

        await repository.SaveChangesAsync(cancellationToken);
    }
}