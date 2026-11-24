using Elysium.Identity.Application.Authentication;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Identity.Infrastructure.Authentication;

public sealed class AccessSessionValidator(IdentityDbContext db) : IAccessSessionValidator
{
    public Task<bool> IsValidAsync(string userId, Guid familyId, string securityStamp,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        return db.RefreshTokens.AsNoTracking().AnyAsync(token =>
            token.UserId == userId && token.FamilyId == familyId &&
            token.RevokedAtUtc == null && token.ExpiresAtUtc > now &&
            token.SecurityStamp == securityStamp && token.User.IsActive &&
            token.User.SecurityStamp == securityStamp &&
            (!token.User.LockoutEnabled || token.User.LockoutEnd == null ||
             token.User.LockoutEnd <= now), cancellationToken);
    }
}
