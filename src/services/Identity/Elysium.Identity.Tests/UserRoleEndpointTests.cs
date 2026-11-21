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

public class UserRoleEndpointTests
{
    [Theory]
    [InlineData(false, HttpStatusCode.Unauthorized)]
    [InlineData(true, HttpStatusCode.Forbidden)]
    public async Task ChangeRole_WithoutAdministratorAccess_IsRejected(
        bool useCitizenToken,
        HttpStatusCode expectedStatus)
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
                    "Server=127.0.0.1,1;Database=RoleEndpointTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");

                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(testKey)));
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
            $"/api/v1/users/{Guid.NewGuid()}/roles")
        {
            Content = JsonContent.Create(new
            {
                roleName = "VolunteerCoordinator",
                assign = true,
                reason = "Responsibilities changed"
            })
        };

        if (useCitizenToken)
        {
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
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(testKey)),
                    SecurityAlgorithms.HmacSha256));

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    new JwtSecurityTokenHandler().WriteToken(token));
        }

        var correlationId = Guid.NewGuid().ToString();
        request.Headers.Add("X-Correlation-ID", correlationId);

        using var response = await client.SendAsync(request);

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var problem = body.RootElement;

        Assert.Equal(
            (int)expectedStatus,
            problem.GetProperty("status").GetInt32());

        Assert.Equal(
            request.RequestUri!.AbsolutePath,
            problem.GetProperty("instance").GetString());

        Assert.Equal(
            correlationId,
            problem.GetProperty("correlationId").GetString());

        Assert.Equal(
            correlationId,
            Assert.Single(
                response.Headers.GetValues("X-Correlation-ID")));

        if (!useCitizenToken)
        {
            Assert.Contains(
                response.Headers.WwwAuthenticate,
                value => value.Scheme == "Bearer");
        }
    }
}