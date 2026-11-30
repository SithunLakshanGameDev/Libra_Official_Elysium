using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Elysium.Identity.Application.Features.Settings;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace Elysium.Identity.Tests.Features.Settings;

public sealed class SettingsEndpointTests : IDisposable
{
    private const string TestKey = "TestOnlySigningKey-NotForProduction-123456789!";

    private readonly IUserProfileSettingsService _profiles = Substitute.For<IUserProfileSettingsService>();
    private readonly IDisplayPreferencesService _preferences = Substitute.For<IDisplayPreferencesService>();
    private readonly IPasswordChangeService _passwords = Substitute.For<IPasswordChangeService>();
    private readonly IUserSessionService _sessions = Substitute.For<IUserSessionService>();
    private readonly WebApplicationFactory<Program> _factory;

    public SettingsEndpointTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting(
                "ConnectionStrings:IdentityDatabase",
                "Server=127.0.0.1,1;Database=SettingsEndpointTest;Integrated Security=True;TrustServerCertificate=True");
            builder.UseSetting("Jwt:Issuer", "Elysium.Tests");
            builder.UseSetting("Jwt:Audience", "Elysium.Tests");
            builder.UseSetting("Jwt:SigningKey", Convert.ToBase64String(Encoding.UTF8.GetBytes(TestKey)));
            builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            builder.ConfigureTestServices(services =>
            {
                SessionTestSupport.UseIsolatedValidator(services);
                services.RemoveAll<IUserProfileSettingsService>();
                services.RemoveAll<IDisplayPreferencesService>();
                services.RemoveAll<IPasswordChangeService>();
                services.RemoveAll<IUserSessionService>();
                services.AddSingleton(_profiles);
                services.AddSingleton(_preferences);
                services.AddSingleton(_passwords);
                services.AddSingleton(_sessions);
            });
        });
    }

    public void Dispose() => _factory.Dispose();

    public static TheoryData<string, string> Endpoints => new()
    {
        { "GET", "/api/v1/user-profiles/me" },
        { "PUT", "/api/v1/user-profiles/me" },
        { "GET", "/api/v1/user-preferences/me" },
        { "PUT", "/api/v1/user-preferences/me" },
        { "POST", "/api/v1/password-changes" },
        { "GET", "/api/v1/user-sessions" },
        { "POST", "/api/v1/session-revocations" }
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Endpoint_WithoutToken_Returns401Problem(string method, string path)
    {
        using var response = await SendAsync(method, path, token: null);

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, path);
        response.Headers.WwwAuthenticate.Should().Contain(header => header.Scheme == "Bearer");
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Endpoint_WithTokenWithoutApprovedRole_Returns403Problem(string method, string path)
    {
        using var response = await SendAsync(method, path, Token("NotAnElysiumRole"));

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, path);
    }

    [Theory]
    [InlineData("Citizen")]
    [InlineData("EmergencyCoordinator")]
    [InlineData("SystemAdministrator")]
    public async Task GetProfile_ForAnyApprovedRole_Returns200(string role)
    {
        var userId = Guid.NewGuid().ToString();
        _profiles.GetAsync(userId, Arg.Any<CancellationToken>()).Returns(SettingsResult<UserProfileView>.Success(
            new UserProfileView(userId, "Test User", "user@example.test", null, null, "en", null)));

        using var response = await SendAsync("GET", "/api/v1/user-profiles/me", Token(role, userId));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("loginEmail").GetString().Should().Be("user@example.test");
        body.GetProperty("preferredLanguage").GetString().Should().Be("en");
    }

    [Fact]
    public async Task UpdateProfile_WithValidationFailure_Returns400WithFieldErrors()
    {
        _profiles.UpdateAsync(Arg.Any<string>(), Arg.Any<UpdateUserProfileCommand>(), Arg.Any<CancellationToken>())
            .Returns(SettingsResult<UserProfileView>.Invalid(new Dictionary<string, string[]>
            {
                ["fullName"] = new[] { "Full name is required." }
            }));

        using var response = await SendAsync("PUT", "/api/v1/user-profiles/me", Token("Citizen"));

        var body = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "/api/v1/user-profiles/me");
        body.GetProperty("errors").GetProperty("fullName")[0].GetString().Should().Be("Full name is required.");
    }

    [Fact]
    public async Task UpdateProfile_PassesCallerIdAndBodyToService()
    {
        var userId = Guid.NewGuid().ToString();
        _profiles.UpdateAsync(userId, Arg.Any<UpdateUserProfileCommand>(), Arg.Any<CancellationToken>())
            .Returns(SettingsResult<UserProfileView>.Success(
                new UserProfileView(userId, "Nimal", "n@example.test", null, null, "si", DateTimeOffset.UtcNow)));

        using var response = await SendAsync(
            "PUT",
            "/api/v1/user-profiles/me",
            Token("Citizen", userId),
            new { fullName = "Nimal", contactEmail = (string?)null, phoneNumber = (string?)null, preferredLanguage = "si" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        await _profiles.Received(1).UpdateAsync(
            userId,
            new UpdateUserProfileCommand("Nimal", null, null, "si"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PasswordChange_WithWrongCurrentPassword_Returns422()
    {
        _passwords.ChangeAsync(Arg.Any<string>(), Arg.Any<ChangePasswordCommand>(), Arg.Any<CancellationToken>())
            .Returns(SettingsResult<SettingsUnit>.InvalidState("The current password is incorrect."));

        using var response = await SendAsync("POST", "/api/v1/password-changes", Token("Citizen"));

        var body = await AssertProblemAsync(response, HttpStatusCode.UnprocessableEntity, "/api/v1/password-changes");
        body.GetProperty("detail").GetString().Should().Be("The current password is incorrect.");
    }

    [Fact]
    public async Task PasswordChange_WhenAccepted_Returns204()
    {
        _passwords.ChangeAsync(Arg.Any<string>(), Arg.Any<ChangePasswordCommand>(), Arg.Any<CancellationToken>())
            .Returns(SettingsResult<SettingsUnit>.Success(SettingsUnit.Value));

        using var response = await SendAsync("POST", "/api/v1/password-changes", Token("Citizen"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Sessions_PassesCurrentSessionIdFromSidClaim()
    {
        var userId = Guid.NewGuid().ToString();
        var sessionId = Guid.NewGuid();
        _sessions.ListAsync(userId, sessionId, Arg.Any<CancellationToken>())
            .Returns(SettingsResult<IReadOnlyList<UserSessionView>>.Success(new[]
            {
                new UserSessionView(sessionId, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(7), true)
            }));

        using var response = await SendAsync("GET", "/api/v1/user-sessions", Token("Citizen", userId, sessionId));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetArrayLength().Should().Be(1);
        body[0].GetProperty("isCurrent").GetBoolean().Should().BeTrue();
        body[0].TryGetProperty("tokenHash", out _).Should().BeFalse();
    }

    [Fact]
    public async Task UnknownAccount_Returns404Problem()
    {
        _preferences.GetAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(SettingsResult<DisplayPreferencesView>.NotFound());

        using var response = await SendAsync("GET", "/api/v1/user-preferences/me", Token("Citizen"));

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "/api/v1/user-preferences/me");
    }

    private async Task<HttpResponseMessage> SendAsync(string method, string path, string? token, object? body = null)
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        if (method is "PUT" or "POST")
        {
            request.Content = JsonContent.Create(body ?? new { });
        }

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        request.Headers.Add("X-Correlation-ID", Guid.NewGuid().ToString());
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected, string path)
    {
        response.StatusCode.Should().Be(expected);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetInt32().Should().Be((int)expected);
        body.GetProperty("instance").GetString().Should().Be(path);
        body.GetProperty("correlationId").GetString()
            .Should().Be(response.Headers.GetValues("X-Correlation-ID").Single());
        return body;
    }

    private static string Token(string role, string? userId = null, Guid? sessionId = null)
    {
        var token = new JwtSecurityToken(
            issuer: "Elysium.Tests",
            audience: "Elysium.Tests",
            claims: new[]
            {
                new Claim("sub", userId ?? Guid.NewGuid().ToString()),
                new Claim("sid", (sessionId ?? Guid.NewGuid()).ToString()),
                new Claim("security_stamp", "isolated-test-stamp"),
                new Claim("role", role)
            },
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
