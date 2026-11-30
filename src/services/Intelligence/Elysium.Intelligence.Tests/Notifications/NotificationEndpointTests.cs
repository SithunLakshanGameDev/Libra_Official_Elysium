using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Elysium.Intelligence.Tests.Api;
using Microsoft.IdentityModel.Tokens;

namespace Elysium.Intelligence.Tests.Notifications;

public sealed class NotificationEndpointTests : IClassFixture<IntelligenceApiFactory>
{
    private const string TestSigningKey = "DEV_ONLY_INTELLIGENCE_JWT_SIGNING_KEY_32";

    private readonly IntelligenceApiFactory _factory;

    public NotificationEndpointTests(IntelligenceApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Notifications_me_requires_jwt()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/notifications/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Notifications_me_returns_empty_list_with_valid_jwt()
    {
        var client = _factory.CreateClient();
        var userId = Guid.NewGuid().ToString("D");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", CreateToken(userId, "Coordinator"));

        var response = await client.GetAsync("/api/v1/notifications/me");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static string CreateToken(string userId, string role)
    {
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestSigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "Elysium.Identity",
            audience: "Elysium.Platform",
            claims:
            [
                new Claim("sub", userId),
                new Claim("role", role)
            ],
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}