using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;


namespace Elysium.Identity.Tests;

public class AccountStatusEndpointTests
{
    [Fact]
    public async Task ChangeStatus_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services => SessionTestSupport.UseIsolatedValidator(services));

                builder.UseSetting(
                    "ConnectionStrings:IdentityDatabase",
                    "Server=127.0.0.1,1;Database=EndpointTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");

                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(
                            "TestOnlySigningKey-NotForProduction-123456789!")));
                builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            });

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });

        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"/api/v1/users/{Guid.NewGuid()}/status")
        {
            Content = JsonContent.Create(new
            {
                isActive = false,
                reason = "Account suspended for review"
            })
        };

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains(
            response.Headers.WwwAuthenticate,
            value => value.Scheme == "Bearer");

        Assert.True(response.Headers.Contains("X-Correlation-ID"));
    }

    [Fact]
    public async Task ChangeStatus_WithCitizenToken_ReturnsForbidden()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services => SessionTestSupport.UseIsolatedValidator(services));

                builder.UseSetting(
                    "ConnectionStrings:IdentityDatabase",
                    "Server=127.0.0.1,1;Database=EndpointTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");

                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(
                            "TestOnlySigningKey-NotForProduction-123456789!")));
                builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            });

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });

        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"/api/v1/users/{Guid.NewGuid()}/status")
        {
            Content = JsonContent.Create(new
            {
                isActive = false,
                reason = "Account suspended for review"
            })
        };

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                "TestOnlySigningKey-NotForProduction-123456789!"));

        var token = new JwtSecurityToken(
            issuer: "Elysium.Tests",
            audience: "Elysium.Tests",
            claims: new[]
            {
                new Claim("sub", Guid.NewGuid().ToString()),
                new Claim("sid", Guid.NewGuid().ToString()),
                new Claim("security_stamp", "isolated-test-stamp"),
                new Claim("role", "Citizen")
            },
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256));

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            new JwtSecurityTokenHandler().WriteToken(token));

        using var response = await client.SendAsync(request);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);

        Assert.True(response.Headers.Contains("X-Correlation-ID"));

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var problem = body.RootElement;

        Assert.Equal(
            (int)response.StatusCode,
            problem.GetProperty("status").GetInt32());

        Assert.False(string.IsNullOrWhiteSpace(
            problem.GetProperty("title").GetString()));

        Assert.Equal(
            request.RequestUri!.AbsolutePath,
            problem.GetProperty("instance").GetString());

        var headerCorrelationId = Assert.Single(
            response.Headers.GetValues("X-Correlation-ID"));

        Assert.True(Guid.TryParse(headerCorrelationId, out var parsedId));
        Assert.NotEqual(Guid.Empty, parsedId);

        Assert.Equal(
            headerCorrelationId,
            problem.GetProperty("correlationId").GetString());
    }
}