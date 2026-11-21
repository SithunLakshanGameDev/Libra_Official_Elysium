using Elysium.Resources.Application.Inventory;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Resources.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddResourcesApplication(this IServiceCollection services)
    {
        services.AddScoped<InventoryService>();
        return services;
    }
}