using Elysium.Identity.Application.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Elysium.Identity.Tests;

internal static class SessionTestSupport
{
    public static void UseIsolatedValidator(IServiceCollection services)
    {
        services.RemoveAll<IAccessSessionValidator>();
        services.AddScoped<IAccessSessionValidator, IsolatedValidator>();
    }

    private sealed class IsolatedValidator : IAccessSessionValidator
    {
        public Task<bool> IsValidAsync(string userId, Guid familyId, string securityStamp,
            CancellationToken cancellationToken = default) => Task.FromResult(true);
    }
}
