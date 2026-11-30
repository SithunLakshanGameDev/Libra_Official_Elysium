using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Elysium.Identity.Infrastructure.Features.Settings.Services;

public sealed class UserSessionService : IUserSessionService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SettingsDbContext _db;
    private readonly TimeProvider _clock;
    private readonly ILogger<UserSessionService> _logger;

    public UserSessionService(
        UserManager<ApplicationUser> userManager,
        SettingsDbContext db,
        TimeProvider clock,
        ILogger<UserSessionService> logger)
    {
        _userManager = userManager;
        _db = db;
        _clock = clock;
        _logger = logger;
    }

    public async Task<SettingsResult<IReadOnlyList<UserSessionView>>> ListAsync(
        string userId,
        Guid? currentSessionId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return SettingsResult<IReadOnlyList<UserSessionView>>.NotFound();
        }

        var now = _clock.GetUtcNow();
        var stamp = user.SecurityStamp ?? string.Empty;

        // Date comparisons run in memory so the query also works on SQLite test databases.
        var unrevoked = await _db.RefreshTokens
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .Select(x => new { x.FamilyId, x.CreatedAtUtc, x.ExpiresAtUtc, x.SecurityStamp })
            .ToListAsync(cancellationToken);

        var active = unrevoked
            .Where(x => x.ExpiresAtUtc > now && string.Equals(x.SecurityStamp, stamp, StringComparison.Ordinal))
            .GroupBy(x => x.FamilyId)
            .Select(group => group.OrderByDescending(x => x.CreatedAtUtc).First())
            .ToList();

        if (active.Count == 0)
        {
            return SettingsResult<IReadOnlyList<UserSessionView>>.Success(Array.Empty<UserSessionView>());
        }

        var familyIds = active.Select(x => x.FamilyId).ToList();

        var familyStarts = (await _db.RefreshTokens
                .AsNoTracking()
                .Where(x => x.UserId == userId && familyIds.Contains(x.FamilyId))
                .Select(x => new { x.FamilyId, x.CreatedAtUtc })
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.FamilyId)
            .ToDictionary(group => group.Key, group => group.Min(x => x.CreatedAtUtc));

        IReadOnlyList<UserSessionView> sessions = active
            .Select(token => new UserSessionView(
                token.FamilyId,
                familyStarts.GetValueOrDefault(token.FamilyId, token.CreatedAtUtc),
                token.CreatedAtUtc,
                token.ExpiresAtUtc,
                token.FamilyId == currentSessionId))
            .OrderByDescending(session => session.IsCurrent)
            .ThenByDescending(session => session.LastRefreshedAtUtc)
            .ToList();

        return SettingsResult<IReadOnlyList<UserSessionView>>.Success(sessions);
    }

    public async Task<SettingsResult<SettingsUnit>> RevokeAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return SettingsResult<SettingsUnit>.NotFound();
        }

        var revoked = await RevokeRefreshTokensAsync(userId, cancellationToken);

        var stampResult = await _userManager.UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
        {
            return SettingsResult<SettingsUnit>.InvalidState("Sessions could not be signed out. Try again.");
        }

        _logger.LogInformation(
            "All sessions revoked for user {UserId}; {RevokedCount} refresh tokens revoked.",
            userId,
            revoked);

        return SettingsResult<SettingsUnit>.Success(SettingsUnit.Value);
    }

    private async Task<int> RevokeRefreshTokensAsync(string userId, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow();

        return await _db.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.RevokedAtUtc, now), cancellationToken);
    }
}
