using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Elysium.Identity.Application.Users;
using Elysium.Identity.Infrastructure.Users;
using Elysium.Identity.Application.Authentication;
using Elysium.Identity.Infrastructure.Authentication;

namespace Elysium.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("IdentityDatabase")
            ?? throw new InvalidOperationException(
                "The IdentityDatabase connection string is missing.");

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<IdentityDbContext>();

        services.Configure<DemoAccountOptions>(
        configuration.GetSection(DemoAccountOptions.SectionName));

        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IAccountStatusService, AccountStatusService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IUserDirectoryService, UserDirectoryService>();
        services.AddScoped<IAuthenticationService, IdentityAuthenticationService>();

        services.AddScoped<IAccessSessionValidator, AccessSessionValidator>();
        services.AddScoped<Elysium.Identity.Application.Organisations.IOrganisationService,
            Elysium.Identity.Infrastructure.Organisations.OrganisationService>();
        return services;
    }
}