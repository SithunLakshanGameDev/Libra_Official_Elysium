using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Identity.Infrastructure.Features.Settings.Services;

public sealed class UserProfileSettingsService : IUserProfileSettingsService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SettingsDbContext _db;
    private readonly IValidator<UpdateUserProfileCommand> _validator;
    private readonly TimeProvider _clock;
    private readonly ILogger<UserProfileSettingsService> _logger;

    public UserProfileSettingsService(
        UserManager<ApplicationUser> userManager,
        SettingsDbContext db,
        IValidator<UpdateUserProfileCommand> validator,
        TimeProvider clock,
        ILogger<UserProfileSettingsService> logger)
    {
        _userManager = userManager;
        _db = db;
        _validator = validator;
        _clock = clock;
        _logger = logger;
    }

    public async Task<SettingsResult<UserProfileView>> GetAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return SettingsResult<UserProfileView>.NotFound();
        }

        var settings = await _db.UserProfileSettings
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        return SettingsResult<UserProfileView>.Success(ToView(user, settings));
    }

    public async Task<SettingsResult<UserProfileView>> UpdateAsync(
        string userId,
        UpdateUserProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            return SettingsResult<UserProfileView>.Invalid(validation);
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return SettingsResult<UserProfileView>.NotFound();
        }

        var fullName = command.FullName!.Trim();
        var phoneNumber = string.IsNullOrWhiteSpace(command.PhoneNumber) ? null : command.PhoneNumber.Trim();

        if (!string.Equals(user.PhoneNumber, phoneNumber, StringComparison.Ordinal))
        {
            // Assigned directly: UserManager.SetPhoneNumberAsync rotates the security stamp and would end every session.
            user.PhoneNumber = phoneNumber;
            user.PhoneNumberConfirmed = false;
        }

        user.FullName = fullName;

        var identityResult = await _userManager.UpdateAsync(user);

        if (!identityResult.Succeeded)
        {
            return SettingsResult<UserProfileView>.Invalid(new Dictionary<string, string[]>
            {
                ["profile"] = identityResult.Errors.Select(error => error.Description).ToArray()
            });
        }

        var settings = await _db.UserProfileSettings
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        if (settings is null)
        {
            settings = new UserProfileSettings { UserId = userId };
            _db.UserProfileSettings.Add(settings);
        }

        settings.ContactEmail = string.IsNullOrWhiteSpace(command.ContactEmail) ? null : command.ContactEmail.Trim();
        settings.PreferredLanguage = command.PreferredLanguage!;
        settings.UpdatedAtUtc = _clock.GetUtcNow();

        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Profile settings updated for user {UserId}.", userId);

        return SettingsResult<UserProfileView>.Success(ToView(user, settings));
    }

    private static UserProfileView ToView(ApplicationUser user, UserProfileSettings? settings) =>
        new(
            user.Id,
            user.FullName,
            user.Email ?? string.Empty,
            settings?.ContactEmail,
            user.PhoneNumber,
            settings?.PreferredLanguage ?? SettingsRules.DefaultLanguage,
            settings?.UpdatedAtUtc);
}
