using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Identity.Infrastructure.Features.Settings.Services;

public sealed class PasswordChangeService : IPasswordChangeService
{
    private const string PasswordMismatchCode = "PasswordMismatch";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SettingsDbContext _db;
    private readonly IValidator<ChangePasswordCommand> _validator;
    private readonly TimeProvider _clock;
    private readonly ILogger<PasswordChangeService> _logger;

    public PasswordChangeService(
        UserManager<ApplicationUser> userManager,
        SettingsDbContext db,
        IValidator<ChangePasswordCommand> validator,
        TimeProvider clock,
        ILogger<PasswordChangeService> logger)
    {
        _userManager = userManager;
        _db = db;
        _validator = validator;
        _clock = clock;
        _logger = logger;
    }

    public async Task<SettingsResult<SettingsUnit>> ChangeAsync(
        string userId,
        ChangePasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            return SettingsResult<SettingsUnit>.Invalid(validation);
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return SettingsResult<SettingsUnit>.NotFound();
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return SettingsResult<SettingsUnit>.InvalidState(
                "Too many incorrect attempts. Wait a few minutes before trying again.");
        }

        var result = await _userManager.ChangePasswordAsync(user, command.CurrentPassword!, command.NewPassword!);

        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Code == PasswordMismatchCode))
            {
                await _userManager.AccessFailedAsync(user);
                _logger.LogWarning("Password change rejected for user {UserId}: current password incorrect.", userId);

                return SettingsResult<SettingsUnit>.InvalidState("The current password is incorrect.");
            }

            return SettingsResult<SettingsUnit>.Invalid(new Dictionary<string, string[]>
            {
                ["newPassword"] = result.Errors.Select(error => error.Description).ToArray()
            });
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        // ChangePasswordAsync already rotated the security stamp; revoking refresh tokens ends the sessions outright.
        var now = _clock.GetUtcNow();
        await _db.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.RevokedAtUtc, now), cancellationToken);

        _logger.LogInformation("Password changed for user {UserId}; all sessions signed out.", userId);

        return SettingsResult<SettingsUnit>.Success(SettingsUnit.Value);
    }
}
