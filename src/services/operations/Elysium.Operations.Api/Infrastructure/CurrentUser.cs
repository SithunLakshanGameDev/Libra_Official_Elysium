using System.Security.Claims;
using Elysium.Operations.Application.Security;

namespace Elysium.Operations.Api.Infrastructure;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId => Guid.TryParse(Principal?.FindFirstValue("sub"), out var id) ? id : null;

    public string? Email
    {
        get
        {
            var email = Principal?.FindFirstValue("email")
                        ?? Principal?.FindFirstValue(ClaimTypes.Email);
            return string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        }
    }

    public bool IsInAnyRole(params string[] roles) => roles.Any(r => Principal?.IsInRole(r) == true);
}