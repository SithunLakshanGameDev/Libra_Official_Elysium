namespace Elysium.Identity.Application.Authentication;

public interface IAccessSessionValidator
{
    Task<bool> IsValidAsync(string userId, Guid familyId, string securityStamp,
        CancellationToken cancellationToken = default);
}
