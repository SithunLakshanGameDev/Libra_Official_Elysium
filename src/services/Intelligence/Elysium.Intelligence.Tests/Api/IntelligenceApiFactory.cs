using Elysium.Intelligence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Elysium.Intelligence.Tests.Api;

public sealed class IntelligenceApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<IntelligenceDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<IntelligenceDbContext>>();
            services.RemoveAll<IntelligenceDbContext>();

            services.AddDbContext<IntelligenceDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
