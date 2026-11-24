using System.Security.Claims;
using Elysium.Identity.Application.Authorization;

namespace Elysium.Identity.Api.Authorization;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity
            ?.IsAuthenticated == true;

    public string? UserId
    {
        get
        {
            if (!IsAuthenticated)
            {
                return null;
            }

            var user = _httpContextAccessor.HttpContext?.User;

            return user?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user?.FindFirstValue("sub");
        }
    }

    public bool IsInRole(string roleName)
    {
        return IsAuthenticated &&
            _httpContextAccessor.HttpContext?.User
                .IsInRole(roleName) == true;
    }
}