using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Contracts.Authentication;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Identity.Tests.Features.Settings;

// Creates and deletes its own GUID-named database; never touches the developer database.
public sealed class SettingsSqlFixture : IAsyncLifetime
{
    private const string Key = "IntegrationOnly-NotForProduction-1234567890123456!";
    private string? _databaseName;

    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var connection = Environment.GetEnvironmentVariable("IDENTITY_TEST_SQL");
        if (string.IsNullOrWhiteSpace(connection)) return;

        _databaseName = "Elysium_Identity_Verification_" + Guid.NewGuid().ToString("N");
        var builder = new SqlConnectionStringBuilder(connection) { InitialCatalog = _databaseName };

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
        await scope.ServiceProvider.GetRequiredService<IdentityDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<SettingsDbContext>().Database.MigrateAsync();

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in IdentityRoles.All)
            (await roles.CreateAsync(new IdentityRole(name))).Succeeded.Should().BeTrue();
    }

    public HttpClient Client(string? token = null)
    {
        var client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        if (token is not null) client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        return client;
    }

    public async Task<(string Id, string Email, string Password)> Person(string role)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var email = Guid.NewGuid().ToString("N") + "@example.test";
        var password = "Test!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(16)) + "a1";
        var user = new ApplicationUser { UserName = email, Email = email, FullName = "Fictional Settings Account", IsActive = true };
        (await users.CreateAsync(user, password)).Succeeded.Should().BeTrue();
        (await users.AddToRoleAsync(user, role)).Succeeded.Should().BeTrue();
        return (user.Id, email, password);
    }

    public async Task<LoginResponse> Login(string email, string password)
    {
        using var client = Client();
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }

    public async Task DisposeAsync()
    {
        if (_databaseName is null || Factory is null) return;

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            db.Database.GetDbConnection().Database.Should().StartWith("Elysium_Identity_Verification_");
            await db.Database.EnsureDeletedAsync();
        }

        await Factory.DisposeAsync();
    }
}

public sealed class SettingsSqlIntegrationTests(SettingsSqlFixture fixture) : IClassFixture<SettingsSqlFixture>
{
    [SqlFact]
    public async Task Coordinator_UpdatesSettings_ThenPasswordChangeSignsOutEverySession()
    {
        var person = await fixture.Person(IdentityRoles.EmergencyCoordinator);
        var login = await fixture.Login(person.Email, person.Password);
        using var client = fixture.Client(login.AccessToken);

        using (var profile = await client.PutAsJsonAsync("/api/v1/user-profiles/me", new
               {
                   fullName = "Coordinator Silva",
                   contactEmail = "duty@example.test",
                   phoneNumber = "+94 11 234 5678",
                   preferredLanguage = "si"
               }))
        {
            profile.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await profile.Content.ReadFromJsonAsync<JsonElement>();
            body.GetProperty("loginEmail").GetString().Should().Be(person.Email);
            body.GetProperty("preferredLanguage").GetString().Should().Be("si");
        }

        using (var preferences = await client.PutAsJsonAsync("/api/v1/user-preferences/me",
                   new { theme = "dark", timeZone = "Asia/Colombo", dateFormat = "yyyy-MM-dd" }))
        {
            preferences.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        using (var sessions = await client.GetAsync("/api/v1/user-sessions"))
        {
            sessions.StatusCode.Should().Be(HttpStatusCode.OK, "a profile update must not end the session");
            var body = await sessions.Content.ReadFromJsonAsync<JsonElement>();
            body.EnumerateArray().Should().ContainSingle(s => s.GetProperty("isCurrent").GetBoolean());
        }

        using (var wrong = await client.PostAsJsonAsync("/api/v1/password-changes",
                   new { currentPassword = "Wrong-Password-1", newPassword = "Brand-New-Pass-22" }))
        {
            wrong.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        using (var change = await client.PostAsJsonAsync("/api/v1/password-changes",
                   new { currentPassword = person.Password, newPassword = "Brand-New-Pass-22" }))
        {
            change.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        using (var afterChange = await client.GetAsync("/api/v1/user-profiles/me"))
        {
            afterChange.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        using (var refresh = await fixture.Client().PostAsJsonAsync("/api/v1/auth/refresh",
                   new { refreshToken = login.RefreshToken }))
        {
            refresh.IsSuccessStatusCode.Should().BeFalse();
        }

        var relogin = await fixture.Login(person.Email, "Brand-New-Pass-22");
        using var fresh = fixture.Client(relogin.AccessToken);
        var prefs = await fresh.GetFromJsonAsync<JsonElement>("/api/v1/user-preferences/me");
        prefs.GetProperty("theme").GetString().Should().Be("dark");
    }

    [SqlFact]
    public async Task SessionRevocation_SignsOutCallerAndOtherSessions()
    {
        var person = await fixture.Person(IdentityRoles.Citizen);
        var first = await fixture.Login(person.Email, person.Password);
        var second = await fixture.Login(person.Email, person.Password);

        using var firstClient = fixture.Client(first.AccessToken);
        using var secondClient = fixture.Client(second.AccessToken);

        var sessions = await firstClient.GetFromJsonAsync<JsonElement>("/api/v1/user-sessions");
        sessions.GetArrayLength().Should().Be(2);

        using (var revoke = await firstClient.PostAsync("/api/v1/session-revocations", null))
        {
            revoke.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        (await firstClient.GetAsync("/api/v1/user-sessions")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await secondClient.GetAsync("/api/v1/user-sessions")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SqlFact]
    public async Task SettingsMigration_DownRemovesOnlySettingsTables()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var settings = scope.ServiceProvider.GetRequiredService<SettingsDbContext>();
        var identity = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var migrator = settings.GetInfrastructure().GetRequiredService<IMigrator>();

        await migrator.MigrateAsync(Migration.InitialDatabase);

        (await TableExistsAsync(identity, "UserProfileSettings")).Should().BeFalse();
        (await TableExistsAsync(identity, "UserDisplayPreferences")).Should().BeFalse();
        (await TableExistsAsync(identity, "AspNetUsers")).Should().BeTrue();
        (await TableExistsAsync(identity, "RefreshTokens")).Should().BeTrue();

        await settings.Database.MigrateAsync();
        (await TableExistsAsync(identity, "UserProfileSettings")).Should().BeTrue();
    }

    private static async Task<bool> TableExistsAsync(DbContext db, string table) =>
        await db.Database
            .SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = {table}")
            .SingleAsync() == 1;
}
