using Elysium.Intelligence.Application.Integration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Elysium.Intelligence.Infrastructure.Messaging;

public sealed class OutboxPublisherHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;

    public OutboxPublisherHostedService(IServiceScopeFactory scopes)
    {
        _scopes = scopes;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await PublishOnceAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await PublishOnceAsync(stoppingToken);
        }
    }

    private async Task PublishOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopes.CreateScope();
            var publisher = scope.ServiceProvider.GetRequiredService<OutboxDispatchService>();
            await publisher.PublishPendingAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            // The row stays unpublished until a later tick, or is dead-lettered after repeated failures.
        }
    }
}
