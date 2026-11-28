using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Elysium.Identity.Tests;

public class CorrelationIdTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("invalid-id")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("b845bda2-097a-4d6d-a418-e073cd4d11df")]
    public async Task Health_ReturnsValidCorrelationId(string? suppliedId)
    {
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

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/health");

        if (suppliedId is not null)
        {
            request.Headers.Add("X-Correlation-ID", suppliedId);
        }

        using var response = await client.SendAsync(request);

        response.EnsureSuccessStatusCode();

        Assert.True(response.Headers.TryGetValues(
            "X-Correlation-ID",
            out var values));

        var returnedValue = Assert.Single(values!);

        Assert.True(Guid.TryParse(returnedValue, out var returnedId));
        Assert.NotEqual(Guid.Empty, returnedId);

        if (Guid.TryParse(suppliedId, out var originalId) &&
            originalId != Guid.Empty)
        {
            Assert.Equal(originalId, returnedId);
        }
    }
}