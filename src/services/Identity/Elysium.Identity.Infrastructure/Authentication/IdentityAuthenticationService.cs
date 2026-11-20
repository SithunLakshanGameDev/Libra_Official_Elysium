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
}