using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.Tokens;

namespace Elysium.Identity.Tests;

public class AccountStatusValidationTests
{
    [Fact]
    public async Task ChangeStatus_WithShortReason_ReturnsValidationProblem()
    {
        const string testKey =
            "TestOnlySigningKey-NotForProduction-123456789!";

        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services => SessionTestSupport.UseIsolatedValidator(services));

                builder.UseSetting(
                    "ConnectionStrings:IdentityDatabase",
                    "Server=127.0.0.1,1;Database=ValidationTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");

                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(testKey)));
                builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            });

        using var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });

        var token = new JwtSecurityToken(
            issuer: "Elysium.Tests",
            audience: "Elysium.Tests",
            claims: new[]
            {
                new Claim("sub", Guid.NewGuid().ToString()),
                new Claim("sid", Guid.NewGuid().ToString()),
                new Claim("security_stamp", "isolated-test-stamp"),
                new Claim("role", "SystemAdministrator")
            },
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(testKey)),
                SecurityAlgorithms.HmacSha256));

        using var request = new HttpRequestMessage(
            HttpMethod.Patch,
            $"/api/v1/users/{Guid.NewGuid()}/status")
        {
            Content = JsonContent.Create(new
            {
                isActive = false,
                reason = "x"
            })
        };

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            new JwtSecurityTokenHandler().WriteToken(token));

        var correlationId = Guid.NewGuid().ToString();
        request.Headers.Add("X-Correlation-ID", correlationId);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var problem = body.RootElement;

        Assert.Equal(400, problem.GetProperty("status").GetInt32());
        Assert.Equal(
            "One or more validation errors occurred.",
            problem.GetProperty("title").GetString());

        Assert.Equal(
            request.RequestUri!.AbsolutePath,
            problem.GetProperty("instance").GetString());

        Assert.Equal(
            correlationId,
            problem.GetProperty("correlationId").GetString());

        Assert.Equal(
            correlationId,
            Assert.Single(response.Headers.GetValues("X-Correlation-ID")));

        var errors = problem.GetProperty("errors");

        Assert.Contains(
            errors.EnumerateObject(),
            field => string.Equals(
                field.Name,
                "Reason",
                StringComparison.OrdinalIgnoreCase)
                && field.Value.GetArrayLength() > 0);
    }
}