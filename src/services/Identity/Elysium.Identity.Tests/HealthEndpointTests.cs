using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Elysium.Identity.Tests;

public class HealthEndpointTests
{
    [Fact]
    public async Task Health_ReturnsOkAndHealthy()
    {
        // Arrange: start the API inside the test process.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(
                        System.Text.Encoding.UTF8.GetBytes(
                            "TestOnlySigningKey-NotForProduction-123456789!")));
                builder.UseSetting("Jwt:AccessTokenMinutes", "15");

                // Placeholder only: this test never connects to SQL Server.
                builder.UseSetting(
                    "ConnectionStrings:IdentityDatabase",
                    "Server=127.0.0.1,1;Database=HealthTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");
            });

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });

        // Act: request the health endpoint.
        using var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        // Assert: check the status and response text.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body);
    }
}
