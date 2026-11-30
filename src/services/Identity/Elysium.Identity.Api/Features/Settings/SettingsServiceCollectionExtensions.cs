using Elysium.Identity.Api.Features.Settings;
using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Application.Features.Settings.Validation;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Features.Settings.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

public static class SettingsServiceCollectionExtensions
{
    /// <summary>Registers the user Settings feature (ADR-006). The only line added to Program.cs.</summary>
    public static IServiceCollection AddSettingsFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SettingsDbContext>(options => options.UseSqlServer(
            configuration.GetConnectionString("IdentityDatabase"),
            sql => sql.MigrationsHistoryTable(SettingsDbContext.MigrationsHistoryTable)));

        services.AddValidatorsFromAssemblyContaining<UpdateUserProfileCommandValidator>(includeInternalTypes: false);

        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IUserProfileSettingsService, UserProfileSettingsService>();
        services.AddScoped<IDisplayPreferencesService, DisplayPreferencesService>();
        services.AddScoped<IPasswordChangeService, PasswordChangeService>();
        services.AddScoped<IUserSessionService, UserSessionService>();

        services.AddAuthorization(SettingsPolicies.AddSelfPolicy);

        return services;
    }
}
