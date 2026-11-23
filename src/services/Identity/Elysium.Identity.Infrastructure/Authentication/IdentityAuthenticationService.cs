using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Elysium.Identity.Application.Authentication;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Authentication;

public sealed class IdentityAuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IdentityDbContext _db;
    private readonly JwtOptions _jwtOptions;

    public IdentityAuthenticationService(
        UserManager<ApplicationUser> userManager,
        IdentityDbContext db,
        IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _db = db;
        _jwtOptions = jwtOptions.Value;
    }

    public Task<string?> GetDisplayNameAsync(string userId, CancellationToken cancellationToken) =>
        _db.Users.AsNoTracking()
            .Where(user => user.Id == userId && user.IsActive)
            .Select(user => user.FullName == "" ? (user.UserName ?? user.Id) : user.FullName)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<AuthenticationTokens?> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = await _userManager.FindByEmailAsync(email.Trim());

        if (user is null || !user.IsActive)
        {
            return null;
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            if (await _userManager.GetLockoutEnabledAsync(user))
            {
                var failureResult =
                    await _userManager.AccessFailedAsync(user);

                if (!failureResult.Succeeded)
                {
                    return null;
                }
            }

            return null;
        }

        // A failed concurrent update must not result in issuing tokens.
        if (user.AccessFailedCount > 0)
        {
            var resetResult =
                await _userManager.ResetAccessFailedCountAsync(user);

            if (!resetResult.Succeeded)
            {
                return null;
            }
        }

        // This login flow does not yet support a second authentication factor.
        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            return null;
        }

        var securityStamp = await _userManager.GetSecurityStampAsync(user);

        if (string.IsNullOrWhiteSpace(securityStamp))
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;
        var accessExpiresAt =
            now.AddMinutes(_jwtOptions.AccessTokenMinutes);

        // Initial local policy: refresh tokens expire after seven days.
        var refreshExpiresAt = now.AddDays(7);
        var familyId = Guid.NewGuid();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("sid", familyId.ToString()),
            new("security_stamp", securityStamp)
        };

        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
        {
            claims.Add(new Claim("role", role));
        }

        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_jwtOptions.SigningKey));

        var jwt = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: accessExpiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256));

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        var rawRefreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var refreshTokenHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(rawRefreshToken)));

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            FamilyId = familyId,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshExpiresAt,
            SecurityStamp = securityStamp
        });

        await _db.SaveChangesAsync(cancellationToken);

        return new AuthenticationTokens(
            accessToken,
            accessExpiresAt,
            rawRefreshToken,
            refreshExpiresAt);
    }

        public async Task<AuthenticationTokens?> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken) ||
            refreshToken.Length > 512)
        {
            return null;
        }

        var tokenHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

        // Find the session without tracking a potentially stale token.
        var familyId = await _db.RefreshTokens
            .AsNoTracking()
            .Where(token => token.TokenHash == tokenHash)
            .Select(token => (Guid?)token.FamilyId)
            .SingleOrDefaultAsync(cancellationToken);

        if (familyId is null)
        {
            return null;
        }

        await using var transaction =
            await _db.Database.BeginTransactionAsync(cancellationToken);

        var lockResource = $"Identity.RefreshFamily:{familyId.Value:D}";

        // Parameterized SQL. The lock is released on commit or rollback.
        await _db.Database.ExecuteSqlInterpolatedAsync($@"
            DECLARE @lockResult int;

            EXEC @lockResult = sys.sp_getapplock
                @Resource = {lockResource},
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 10000;

            IF @lockResult < 0
                THROW 51000, 'Could not acquire refresh session lock.', 1;
            ", cancellationToken);

        // Read again after acquiring the session lock.
        var storedToken = await _db.RefreshTokens
            .SingleOrDefaultAsync(
                token => token.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null)
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;

        // A reused, revoked or expired token invalidates this session.
        if (storedToken.RevokedAtUtc is not null ||
            storedToken.ExpiresAtUtc <= now)
        {
            await RevokeRefreshFamilyAsync(
                familyId.Value, now, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId);

        if (user is null ||
            !user.IsActive ||
            await _userManager.IsLockedOutAsync(user) ||
            await _userManager.GetTwoFactorEnabledAsync(user))
        {
            await RevokeRefreshFamilyAsync(
                familyId.Value, now, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var securityStamp =
            await _userManager.GetSecurityStampAsync(user);

        if (string.IsNullOrWhiteSpace(securityStamp) ||
            !string.Equals(
                securityStamp,
                storedToken.SecurityStamp,
                StringComparison.Ordinal))
        {
            await RevokeRefreshFamilyAsync(
                familyId.Value, now, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        var accessExpiresAt =
            now.AddMinutes(_jwtOptions.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("sid", familyId.Value.ToString()),
            new("security_stamp", securityStamp)
        };

        var roles = await _userManager.GetRolesAsync(user);

        foreach (var role in roles)
        {
            claims.Add(new Claim("role", role));
        }

        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_jwtOptions.SigningKey));

        var jwt = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: accessExpiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256));

        var newRawToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var newTokenHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(newRawToken)));

        var replacement = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newTokenHash,
            FamilyId = familyId.Value,
            CreatedAtUtc = now,

            // Rotation does not extend the original session expiry.
            ExpiresAtUtc = storedToken.ExpiresAtUtc,

            SecurityStamp = securityStamp
        };

        storedToken.RevokedAtUtc = now;
        storedToken.ReplacedByTokenId = replacement.Id;

        _db.RefreshTokens.Add(replacement);

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new AuthenticationTokens(
            new JwtSecurityTokenHandler().WriteToken(jwt),
            accessExpiresAt,
            newRawToken,
            replacement.ExpiresAtUtc);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken) || refreshToken.Length > 512) return;
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
        var family = await _db.RefreshTokens.AsNoTracking()
            .Where(x => x.TokenHash == hash).Select(x => (Guid?)x.FamilyId)
            .SingleOrDefaultAsync(cancellationToken);
        if (family is null) return;
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        var resource = $"Identity.RefreshFamily:{family.Value:D}";
        await _db.Database.ExecuteSqlInterpolatedAsync($@"
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource={resource},
                @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
            IF @result < 0 THROW 51000, 'Could not acquire refresh session lock.', 1;
            ", cancellationToken);
        await RevokeRefreshFamilyAsync(family.Value, DateTimeOffset.UtcNow, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private Task<int> RevokeRefreshFamilyAsync(
        Guid familyId,
        DateTimeOffset revokedAtUtc,
        CancellationToken cancellationToken)
    {
        return _db.RefreshTokens
            .Where(token =>
                token.FamilyId == familyId &&
                token.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    token => token.RevokedAtUtc,
                    (DateTimeOffset?)revokedAtUtc),
                cancellationToken);
    }
}