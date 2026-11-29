using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Application.Volunteers;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Operations.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOperationsApplication(this IServiceCollection services)
    {
        services.AddScoped<IShelterService, ShelterService>();
        services.AddScoped<IAllocationService, AllocationService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IVolunteerService, VolunteerService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IOpportunityService, OpportunityService>();
        return services;
    }
}
