using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Contracts.Users;
using Elysium.Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Elysium.Identity.Tests;

public sealed class UserDirectoryEndpointTests(SqlIdentityFixture fixture) : IClassFixture<SqlIdentityFixture>
{
    private async Task<string> CreateUserAsync(
        string role,
        string fullName,
        bool isActive = true)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var email = Guid.NewGuid().ToString("N") + "@example.test";
        var password = "Test!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16)) + "a1";
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            IsActive = isActive
        };

        Assert.True((await manager.CreateAsync(user, password)).Succeeded);
        Assert.True((await manager.AddToRoleAsync(user, role)).Succeeded);
        return user.Id;
    }

    private async Task<string> TokenForRoleAsync(string role)
    {
        var person = await fixture.Person(role);
        var login = await fixture.Login(person);
        return login.AccessToken;
    }

    [SqlFact]
    public async Task ListByRole_ReturnsOnlyActiveUsersInRole()
    {
        var includedA = await CreateUserAsync(
            IdentityRoles.ShelterAdministrator,
            "Alpha Shelter Lead");

        var includedB = await CreateUserAsync(
            IdentityRoles.ShelterAdministrator,
            "Bravo Shelter Lead");

        var inactiveId = await CreateUserAsync(
            IdentityRoles.ShelterAdministrator,
            "Inactive Shelter Lead",
            isActive: false);

        var citizenId = await CreateUserAsync(IdentityRoles.Citizen, "Active Citizen");

        var token = await TokenForRoleAsync(IdentityRoles.SystemAdministrator);

        using var client = fixture.Client(token);
        using var response = await client.GetAsync(
            "/api/v1/users?role=ShelterAdministrator&page=1&pageSize=100");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<UsersPageResponse>();
        Assert.NotNull(body);

        var ids = body.Items.Select(item => item.UserId).ToHashSet();
        Assert.Contains(includedA, ids);
        Assert.Contains(includedB, ids);
        Assert.DoesNotContain(inactiveId, ids);
        Assert.DoesNotContain(citizenId, ids);

        var names = body.Items.Select(item => item.FullName).ToList();
        Assert.Equal(names.OrderBy(name => name, StringComparer.Ordinal), names);
    }

    [SqlFact]
    public async Task ListByRole_EmergencyCoordinator_CanListShelterAdministrators()
    {
        var shelterUser = await CreateUserAsync(
            IdentityRoles.ShelterAdministrator,
            "Coordinator Visible Admin");

        var token = await TokenForRoleAsync(IdentityRoles.EmergencyCoordinator);

        using var client = fixture.Client(token);
        using var response = await client.GetAsync(
            "/api/v1/users?role=ShelterAdministrator&page=1&pageSize=20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<UsersPageResponse>();
        Assert.NotNull(body);
        Assert.Contains(body.Items, item => item.UserId == shelterUser);
    }

    [Fact]
    public async Task ListByRole_Citizen_ReturnsForbidden()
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
                    "Server=127.0.0.1,1;Database=UserDirectoryCitizenTest;" +
                    "Integrated Security=True;TrustServerCertificate=True");
                builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
                builder.UseSetting("Jwt:Audience", "Elysium.Tests");
                builder.UseSetting(
                    "Jwt:SigningKey",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes(testKey)));
                builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            });

        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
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
                new Claim("role", IdentityRoles.Citizen)
            },
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(testKey)),
                SecurityAlgorithms.HmacSha256));

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/v1/users?role=ShelterAdministrator");

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            new JwtSecurityTokenHandler().WriteToken(token));

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [SqlFact]
    public async Task ListByRole_MissingOrInvalidRole_ReturnsBadRequest()
    {
        var token = await TokenForRoleAsync(IdentityRoles.SystemAdministrator);
        using var client = fixture.Client(token);

        using var missingRole = await client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.BadRequest, missingRole.StatusCode);
        using (var missingBody = JsonDocument.Parse(
                   await missingRole.Content.ReadAsStringAsync()))
        {
            Assert.Equal(400, missingBody.RootElement.GetProperty("status").GetInt32());
        }

        using var invalidRole = await client.GetAsync(
            "/api/v1/users?role=NotARealRole");
        Assert.Equal(HttpStatusCode.BadRequest, invalidRole.StatusCode);
        using (var invalidBody = JsonDocument.Parse(
                   await invalidRole.Content.ReadAsStringAsync()))
        {
            Assert.Equal(400, invalidBody.RootElement.GetProperty("status").GetInt32());
        }
    }
}