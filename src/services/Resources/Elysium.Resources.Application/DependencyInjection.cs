using Elysium.Resources.Application.Integration;
using Elysium.Resources.Application.Inventory;
using Elysium.Resources.Application.Workflow;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Resources.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddResourcesApplication(this IServiceCollection services)
    {
        services.AddScoped<InventoryService>();
        services.AddScoped<ReservationWorkflowService>();
        services.AddScoped<ResourceAllocationEventService>();
        return services;
    }
}