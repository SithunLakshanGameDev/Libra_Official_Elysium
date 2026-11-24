using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Authentication;
using Elysium.Identity.Contracts.Authentication;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Elysium.Identity.Tests;

public sealed class SqlFactAttribute : FactAttribute
{
    public SqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IDENTITY_TEST_SQL")))
            Skip = "Run the supplied Verify.ps1 with local SQL Server available.";
    }
}

// The fixture only creates/deletes its own GUID-named database. Never uses the developer database.
public sealed class SqlIdentityFixture : IAsyncLifetime
{
    public const string Key = "IntegrationOnly-NotForProduction-1234567890123456!";
    public WebApplicationFactory<Program> Factory { get; private set; } = null!;
    private string? databaseName;

    public async Task InitializeAsync()
    {
        var connection = Environment.GetEnvironmentVariable("IDENTITY_TEST_SQL");
        if (string.IsNullOrWhiteSpace(connection)) return;
        databaseName = "Elysium_Identity_Verification_" + Guid.NewGuid().ToString("N");
        var builder = new SqlConnectionStringBuilder(connection) { InitialCatalog = databaseName };
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            web.UseEnvironment("Testing");
            web.UseSetting("ConnectionStrings:IdentityDatabase", builder.ConnectionString);
            web.UseSetting("Jwt:Issuer", "Elysium.Tests");
            web.UseSetting("Jwt:Audience", "Elysium.Tests");
            web.UseSetting("Jwt:SigningKey", Convert.ToBase64String(Encoding.UTF8.GetBytes(Key)));
            web.UseSetting("Jwt:AccessTokenMinutes", "15");
        });
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await db.Database.MigrateAsync();
        var manager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in IdentityRoles.All)
            Assert.True((await manager.CreateAsync(new IdentityRole(name))).Succeeded);
    }

    public HttpClient Client(string? token = null)
    {
        var client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        if (token is not null) client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        return client;
    }

    public async Task<(string Id, string Email, string Password)> Person(string role = IdentityRoles.Citizen)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var email = Guid.NewGuid().ToString("N") + "@example.test";
        var password = "Test!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16)) + "a1";
        var user = new ApplicationUser { UserName = email, Email = email, FullName = "Fictional Integration Account", IsActive = true };
        Assert.True((await manager.CreateAsync(user, password)).Succeeded);
        Assert.True((await manager.AddToRoleAsync(user, role)).Succeeded);
        return (user.Id, email, password);
    }

    public async Task<LoginResponse> Login((string Id, string Email, string Password) user)
    {
        using var client = Client();
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { user.Email, user.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }

    public async Task DisposeAsync()
    {
        if (databaseName is null || Factory is null) return;
        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            Assert.StartsWith("Elysium_Identity_Verification_", db.Database.GetDbConnection().Database);
            await db.Database.EnsureDeletedAsync();
        }
        await Factory.DisposeAsync();
    }
}

public sealed class SqlSecurityIntegrationTests(SqlIdentityFixture fixture) : IClassFixture<SqlIdentityFixture>
{
    private static async Task AssertProblem(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)expected, body.GetProperty("status").GetInt32());
        Assert.Equal(Assert.Single(response.Headers.GetValues("X-Correlation-ID")),
            body.GetProperty("correlationId").GetString());
        var evidence = Environment.GetEnvironmentVariable("IDENTITY_EVIDENCE_DIRECTORY");
        if (!string.IsNullOrWhiteSpace(evidence))
            await File.AppendAllTextAsync(Path.Combine(evidence, "http-status-evidence.jsonl"),
                JsonSerializer.Serialize(new { status = (int)response.StatusCode,
                    endpoint = body.GetProperty("instance").GetString(),
                    correlationId = body.GetProperty("correlationId").GetString(),
                    verifiedAtUtc = DateTimeOffset.UtcNow }) + Environment.NewLine);
    }

    [SqlFact]
    public async Task Seeder_IsRepeatable_WithHashedFictionalAccountsAndAllRoles()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var password = "Seed!a1" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        var seeder = new IdentitySeeder(roles, users, Microsoft.Extensions.Options.Options.Create(
            new DemoAccountOptions { Enabled = true, Password = password }));
        await seeder.SeedRolesAsync();
        await seeder.SeedDemoAccountsAsync();
        await seeder.SeedRolesAsync();
        await seeder.SeedDemoAccountsAsync();
        foreach (var role in IdentityRoles.All)
        {
            var user = await users.FindByEmailAsync(role.ToLowerInvariant() + "@example.test");
            Assert.NotNull(user);
            Assert.True(await users.IsInRoleAsync(user, role));
            Assert.True(await users.CheckPasswordAsync(user, password));
            Assert.True(user.PasswordHash != password, "Only the Identity password hash is stored.");
        }
        Assert.Equal(IdentityRoles.All.Count, await roles.Roles.CountAsync());
    }

    [SqlFact]
    public async Task OpenApi_DocumentsBearerAndAllProtectedOrganisationOperations()
    {
        using var development = fixture.Factory.WithWebHostBuilder(web =>
        {
            web.UseEnvironment("Development");
            web.UseSetting("DemoAccounts:Enabled", "false");
        });
        using var client = development.CreateClient(new WebApplicationFactoryClientOptions
        { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        using var response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var document = await response.Content.ReadFromJsonAsync<JsonElement>();
        var evidence = Environment.GetEnvironmentVariable("IDENTITY_EVIDENCE_DIRECTORY");
        if (!string.IsNullOrWhiteSpace(evidence))
            await File.WriteAllTextAsync(Path.Combine(evidence, "openapi-v1.json"),
                JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true }));
        Assert.Equal("bearer", document.GetProperty("components").GetProperty("securitySchemes")
            .GetProperty("Bearer").GetProperty("scheme").GetString());
        foreach (var path in document.GetProperty("paths").EnumerateObject())
        {
            if (!path.Name.StartsWith("/api/v1/organisations")) continue;
            foreach (var operation in path.Value.EnumerateObject())
            {
                Assert.True(operation.Value.GetProperty("security")[0].TryGetProperty("Bearer", out _));
                Assert.True(operation.Value.GetProperty("responses").TryGetProperty("401", out _));
                Assert.True(operation.Value.GetProperty("responses").TryGetProperty("403", out _));
            }
        }
        foreach (var route in new[] { "login", "refresh", "logout" })
        {
            var operation = document.GetProperty("paths").GetProperty("/api/v1/auth/" + route).GetProperty("post");
            Assert.False(operation.TryGetProperty("security", out var security) && security.GetArrayLength() > 0);
        }
    }

    [SqlFact]
    public async Task Login_HashesRefreshToken_AndContainsSubjectRolesAndSession()
    {
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(login.AccessToken);
        Assert.Equal(user.Id, jwt.Subject);
        Assert.Contains(jwt.Claims, c => c.Type == "role" && c.Value == IdentityRoles.Citizen);
        Assert.Contains(jwt.Claims, c => c.Type == "sid");
        Assert.Contains(jwt.Claims, c => c.Type == "security_stamp");
        Assert.InRange((login.AccessTokenExpiresAtUtc - DateTimeOffset.UtcNow).TotalMinutes, 13, 16);
        using var anonymous = fixture.Client();
        using var denied = await anonymous.GetAsync("/api/v1/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        using var authenticated = fixture.Client(login.AccessToken);
        using var response = await authenticated.GetAsync("/api/v1/auth/session");
        response.EnsureSuccessStatusCode();
        var profile = await response.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.NotNull(profile);
        Assert.Equal(user.Id, profile.UserId);
        Assert.Equal("Fictional Integration Account", profile.DisplayName);
        Assert.Contains(IdentityRoles.Citizen, profile.Roles);
        Assert.True(response.Headers.CacheControl?.NoStore);
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var stored = await db.RefreshTokens.SingleAsync(x => x.UserId == user.Id);
        Assert.NotEqual(login.RefreshToken, stored.TokenHash);
        Assert.Equal(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(login.RefreshToken))), stored.TokenHash);
        Assert.NotEmpty((await db.Users.SingleAsync(x => x.Id == user.Id)).PasswordHash!);
    }

    [SqlFact]
    public async Task InvalidCredentials_ReturnSafe401()
    {
        using var client = fixture.Client();
        var user = await fixture.Person();
        foreach (var email in new[] { user.Email, "missing-" + Guid.NewGuid() + "@example.test" })
        {
            using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = "Incorrect!1" });
            await AssertProblem(response, HttpStatusCode.Unauthorized);
            Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
        }
    }

    [SqlFact]
    public async Task Rotation_RejectsReuse_RevokesReplacementAndAccessToken()
    {
        var login = await fixture.Login(await fixture.Person());
        using var client = fixture.Client();
        using var first = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = login.RefreshToken });
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var replacement = (await first.Content.ReadFromJsonAsync<LoginResponse>())!;
        Assert.NotEqual(login.RefreshToken, replacement.RefreshToken);
        Assert.Equal(login.RefreshTokenExpiresAtUtc, replacement.RefreshTokenExpiresAtUtc);
        using var access = fixture.Client(replacement.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await access.GetAsync("/api/v1/organisations")).StatusCode);
        using var replay = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = login.RefreshToken });
        await AssertProblem(replay, HttpStatusCode.Unauthorized);
        using var revoked = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = replacement.RefreshToken });
        await AssertProblem(revoked, HttpStatusCode.Unauthorized);
        Assert.Equal(HttpStatusCode.Unauthorized, (await access.GetAsync("/api/v1/organisations")).StatusCode);
    }

    [SqlFact]
    public async Task ConcurrentRefresh_HasOnlyOneWinner_AndReplayRevokesFamily()
    {
        var login = await fixture.Login(await fixture.Person());
        using var client = fixture.Client();
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ =>
            client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = login.RefreshToken })));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Unauthorized);
        var winner = (await responses.Single(r => r.StatusCode == HttpStatusCode.OK).Content.ReadFromJsonAsync<LoginResponse>())!;
        using var response = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = winner.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        foreach (var r in responses) r.Dispose();
    }

    [SqlFact]
    public async Task Logout_IsIdempotent_RejectsRefreshAndAccess_LeavesOtherSessionValid()
    {
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        var other = await fixture.Login(user);
        using var client = fixture.Client();
        for (var i = 0; i < 2; i++)
            Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync("/api/v1/auth/logout",
                new { refreshToken = login.RefreshToken })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { refreshToken = login.RefreshToken })).StatusCode);
        using var access = fixture.Client(login.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await access.GetAsync("/api/v1/organisations")).StatusCode);
        using var otherAccess = fixture.Client(other.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await otherAccess.GetAsync("/api/v1/organisations")).StatusCode);
    }

    [SqlFact]
    public async Task ConcurrentLogoutAndRefresh_LeavesNoUsableSession()
    {
        var login = await fixture.Login(await fixture.Person());
        using var client = fixture.Client();
        var results = await Task.WhenAll(
            client.PostAsJsonAsync("/api/v1/auth/logout", new { refreshToken = login.RefreshToken }),
            client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = login.RefreshToken }));
        Assert.Equal(HttpStatusCode.NoContent, results[0].StatusCode);
        Assert.Contains(results[1].StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Unauthorized });
        if (results[1].StatusCode == HttpStatusCode.OK)
        {
            var replacement = (await results[1].Content.ReadFromJsonAsync<LoginResponse>())!;
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/refresh",
                new { refreshToken = replacement.RefreshToken })).StatusCode);
        }
        foreach (var r in results) r.Dispose();
    }

    [SqlFact]
    public async Task ExpiredRefreshToken_IsRejectedAndMarkedRevoked()
    {
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            await db.RefreshTokens.Where(x => x.UserId == user.Id).ExecuteUpdateAsync(s =>
                s.SetProperty(x => x.ExpiresAtUtc, DateTimeOffset.UtcNow.AddMinutes(-1)));
        }
        using var client = fixture.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { refreshToken = login.RefreshToken })).StatusCode);
        await using var check = fixture.Factory.Services.CreateAsyncScope();
        Assert.NotNull((await check.ServiceProvider.GetRequiredService<IdentityDbContext>()
            .RefreshTokens.SingleAsync(x => x.UserId == user.Id)).RevokedAtUtc);
    }

    [SqlFact]
    public async Task DisabledAccount_RejectsLoginRefreshAndExistingAccess()
    {
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<IdentityDbContext>().Users
                .Where(x => x.Id == user.Id).ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
        using var client = fixture.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/login",
            new { user.Email, user.Password })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { refreshToken = login.RefreshToken })).StatusCode);
        using var access = fixture.Client(login.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await access.GetAsync("/api/v1/organisations")).StatusCode);
    }

    [SqlFact]
    public async Task RoleChange_ImmediatelyInvalidatesOldAccessAndRefresh()
    {
        var admin = await fixture.Login(await fixture.Person(IdentityRoles.SystemAdministrator));
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        using var adminClient = fixture.Client(admin.AccessToken);
        var change = await adminClient.PatchAsJsonAsync($"/api/v1/users/{user.Id}/roles",
            new { roleName = IdentityRoles.PartnerOfficer, assign = true, reason = "Integration role change" });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);
        using var access = fixture.Client(login.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await access.GetAsync("/api/v1/organisations")).StatusCode);
        using var client = fixture.Client();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/refresh",
            new { refreshToken = login.RefreshToken })).StatusCode);
    }

    [SqlFact]
    public async Task Jwt_RejectsWrongIssuerAudienceSignatureExpiryAndMissingSession()
    {
        var user = await fixture.Person();
        var login = await fixture.Login(user);
        var valid = new JwtSecurityTokenHandler().ReadJwtToken(login.AccessToken);
        foreach (var fault in new[] { "issuer", "audience", "signature", "expired", "session" })
        {
            var claims = valid.Claims.Where(c => c.Type is not "nbf" and not "exp" and not "iss" and not "aud");
            if (fault == "session") claims = claims.Where(c => c.Type != "sid");
            var jwt = new JwtSecurityToken(fault == "issuer" ? "wrong" : "Elysium.Tests",
                fault == "audience" ? "wrong" : "Elysium.Tests", claims,
                DateTime.UtcNow.AddHours(-1), fault == "expired" ? DateTime.UtcNow.AddMinutes(-5) : DateTime.UtcNow.AddMinutes(5),
                new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    fault == "signature" ? SqlIdentityFixture.Key + "wrong" : SqlIdentityFixture.Key)), SecurityAlgorithms.HmacSha256));
            using var client = fixture.Client(new JwtSecurityTokenHandler().WriteToken(jwt));
            using var response = await client.GetAsync("/api/v1/organisations");
            await AssertProblem(response, HttpStatusCode.Unauthorized);
        }
    }

    private async Task<Guid> CreateOrg(HttpClient admin, string adminId)
    {
        using var response = await admin.PostAsJsonAsync("/api/v1/organisations",
            new { name = "Fictional Organisation " + Guid.NewGuid().ToString("N"), administratorUserId = adminId, reason = "Integration setup" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    [SqlFact]
    public async Task OrganisationPolicies_Enforce401403_CrossOrganisationAccess_AndAuditChanges()
    {
        var platform = await fixture.Login(await fixture.Person(IdentityRoles.SystemAdministrator));
        var orgAdmin = await fixture.Person();
        var outsider = await fixture.Person();
        using var platformClient = fixture.Client(platform.AccessToken);
        var orgA = await CreateOrg(platformClient, orgAdmin.Id);
        var orgB = await CreateOrg(platformClient, outsider.Id);
        using var anonymous = fixture.Client();
        await AssertProblem(await anonymous.GetAsync($"/api/v1/organisations/{orgA}"), HttpStatusCode.Unauthorized);
        using var manager = fixture.Client((await fixture.Login(orgAdmin)).AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await manager.GetAsync($"/api/v1/organisations/{orgA}")).StatusCode);
        await AssertProblem(await manager.GetAsync($"/api/v1/organisations/{orgB}"), HttpStatusCode.Forbidden);
        await AssertProblem(await manager.PutAsJsonAsync($"/api/v1/organisations/{orgB}/memberships/{orgAdmin.Id}",
            new { role = "Administrator", reason = "Attempt cross organisation" }), HttpStatusCode.Forbidden);
        var correlation = Guid.NewGuid().ToString();
        manager.DefaultRequestHeaders.Add("X-Correlation-ID", correlation);
        Assert.Equal(HttpStatusCode.NoContent, (await manager.PutAsJsonAsync($"/api/v1/organisations/{orgA}/memberships/{outsider.Id}",
            new { role = "Member", reason = "Add fictional member" })).StatusCode);
        using var member = fixture.Client((await fixture.Login(outsider)).AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await member.GetAsync($"/api/v1/organisations/{orgA}/memberships")).StatusCode);
        await AssertProblem(await member.PutAsJsonAsync($"/api/v1/organisations/{orgA}/memberships/{outsider.Id}",
            new { role = "Administrator", reason = "Attempt self promotion" }), HttpStatusCode.Forbidden);
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var audit = await db.OutboxMessages.SingleAsync(x => x.CorrelationId == Guid.Parse(correlation));
        Assert.Equal("OrganisationMembershipChanged", audit.EventType);
        Assert.Contains(outsider.Id, audit.Payload);
        Assert.Null(audit.PublishedAtUtc);
        var memberships = await db.Memberships.Where(x => x.OrganisationId == orgB).ToListAsync();
        Assert.Single(memberships);
        Assert.Equal(outsider.Id, memberships[0].UserId);
    }

    [SqlFact]
    public async Task Membership_ValidatesRole_LastAdministrator_IdempotencyAndRemoval()
    {
        var platform = await fixture.Login(await fixture.Person(IdentityRoles.SystemAdministrator));
        var orgAdmin = await fixture.Person();
        var member = await fixture.Person();
        using var client = fixture.Client(platform.AccessToken);
        var org = await CreateOrg(client, orgAdmin.Id);
        var route = $"/api/v1/organisations/{org}/memberships/";
        await AssertProblem(await client.PutAsJsonAsync(route + member.Id,
            new { role = "SuperUser", reason = "Invalid role" }), HttpStatusCode.BadRequest);
        await AssertProblem(await client.PutAsJsonAsync(route + orgAdmin.Id,
            new { role = "Member", reason = "Remove last administrator" }), HttpStatusCode.Conflict);
        await AssertProblem(await client.PutAsJsonAsync(route + Guid.NewGuid(),
            new { role = "Member", reason = "Unknown account" }), HttpStatusCode.BadRequest);
        await AssertProblem(await client.GetAsync($"/api/v1/organisations/{org}/memberships?pageSize=101"), HttpStatusCode.BadRequest);
        for (var i = 0; i < 2; i++)
            Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync(route + member.Id,
                new { role = "Member", reason = "Join organisation" })).StatusCode);
        await using (var scope = fixture.Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            Assert.Single(await db.Memberships.Where(x => x.OrganisationId == org && x.UserId == member.Id).ToListAsync());
            var events = await db.OutboxMessages.Where(x => x.EventType == "OrganisationMembershipChanged").ToListAsync();
            Assert.Single(events, x => x.Payload.Contains(org.ToString()));
        }
        using var remove = new HttpRequestMessage(HttpMethod.Delete, route + member.Id)
            { Content = JsonContent.Create(new { reason = "Membership ended" }) };
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(remove)).StatusCode);
        using var removedMember = fixture.Client((await fixture.Login(member)).AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await removedMember.GetAsync($"/api/v1/organisations/{org}")).StatusCode);
    }

    [SqlFact]
    public async Task ConcurrentAdministratorDemotions_CannotRemoveBothAdministrators()
    {
        var platform = await fixture.Login(await fixture.Person(IdentityRoles.SystemAdministrator));
        var one = await fixture.Person();
        var two = await fixture.Person();
        using var client = fixture.Client(platform.AccessToken);
        var org = await CreateOrg(client, one.Id);
        var route = $"/api/v1/organisations/{org}/memberships/";
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync(route + two.Id,
            new { role = "Administrator", reason = "Add second administrator" })).StatusCode);
        var results = await Task.WhenAll(new[] { one.Id, two.Id }.Select(id => client.PutAsJsonAsync(route + id,
            new { role = "Member", reason = "Concurrent demotion" })));
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.NoContent);
        Assert.Single(results, x => x.StatusCode == HttpStatusCode.Conflict);
        foreach (var result in results) result.Dispose();
    }
}
