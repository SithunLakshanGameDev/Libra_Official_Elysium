using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Identity.Infrastructure.Features.Settings.Services;

public sealed class DisplayPreferencesService : IDisplayPreferencesService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SettingsDbContext _db;
    private readonly IValidator<UpdateDisplayPreferencesCommand> _validator;
    private readonly TimeProvider _clock;
    private readonly ILogger<DisplayPreferencesService> _logger;

    public DisplayPreferencesService(
        UserManager<ApplicationUser> userManager,
        SettingsDbContext db,
        IValidator<UpdateDisplayPreferencesCommand> validator,
        TimeProvider clock,
        ILogger<DisplayPreferencesService> logger)
    {
        _userManager = userManager;
        _db = db;
        _validator = validator;
        _clock = clock;
        _logger = logger;
    }

    public async Task<SettingsResult<DisplayPreferencesView>> GetAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsActiveUserAsync(userId))
        {
            return SettingsResult<DisplayPreferencesView>.NotFound();
        }

        var preferences = await _db.UserDisplayPreferences
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return SettingsResult<DisplayPreferencesView>.Success(ToView(preferences));
    }

    public async Task<SettingsResult<DisplayPreferencesView>> UpdateAsync(
        string userId,
        UpdateDisplayPreferencesCommand command,
        CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            return SettingsResult<DisplayPreferencesView>.Invalid(validation);
        }

        if (!await IsActiveUserAsync(userId))
        {
            return SettingsResult<DisplayPreferencesView>.NotFound();
        }

        var preferences = await _db.UserDisplayPreferences
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        if (preferences is null)
        {
            preferences = new UserDisplayPreferences { UserId = userId };
            _db.UserDisplayPreferences.Add(preferences);
        }

        preferences.Theme = command.Theme!;
        preferences.TimeZone = command.TimeZone!;
        preferences.DateFormat = command.DateFormat!;
        preferences.UpdatedAtUtc = _clock.GetUtcNow();

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Display preferences updated for user {UserId}.", userId);

        return SettingsResult<DisplayPreferencesView>.Success(ToView(preferences));
    }

    private async Task<bool> IsActiveUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user is { IsActive: true };
    }

    private static DisplayPreferencesView ToView(UserDisplayPreferences? preferences) =>
        new(
            preferences?.Theme ?? SettingsRules.DefaultTheme,
            preferences?.TimeZone ?? SettingsRules.DefaultTimeZone,
            preferences?.DateFormat ?? SettingsRules.DefaultDateFormat,
            preferences?.UpdatedAtUtc);
}
