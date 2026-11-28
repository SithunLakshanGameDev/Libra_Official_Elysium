using System.Security.Claims;
using Elysium.Operations.Application.Security;

namespace Elysium.Operations.Api.Infrastructure;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId => Guid.TryParse(Principal?.FindFirstValue("sub"), out var id) ? id : null;

    public bool IsInAnyRole(params string[] roles) => roles.Any(r => Principal?.IsInRole(r) == true);
}
