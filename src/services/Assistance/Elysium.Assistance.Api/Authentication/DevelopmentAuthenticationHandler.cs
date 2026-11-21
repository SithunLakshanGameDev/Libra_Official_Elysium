using System.Security.Claims;
using System.Text.Encodings.Web;
using Elysium.Assistance.Api.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Elysium.Assistance.Api.Authentication;

internal sealed class DevelopmentAuthenticationHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName =
        "Development";

    public DevelopmentAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions>
            options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult>
        HandleAuthenticateAsync()
    {
        if (!Context.Request.Headers.TryGetValue(
                "X-Test-User-Id",
                out var userIdHeader)
            || !Guid.TryParse(
                userIdHeader.ToString(),
                out var userId)
            || userId == Guid.Empty)
        {
            return Task.FromResult(
                AuthenticateResult.NoResult());
        }

        var claims = new List<Claim>
        {
            new("sub", userId.ToString())
        };

        AddValuesAsClaims(
            claims,
            "X-Test-Permissions",
            AssistanceClaimTypes.Permission);

        AddValuesAsClaims(
            claims,
            "X-Test-Crisis-Scopes",
            AssistanceClaimTypes.CrisisScope);

        AddValuesAsClaims(
            claims,
            "X-Test-Operational-Area-Scopes",
            AssistanceClaimTypes
                .OperationalAreaScope);

        var identity = new ClaimsIdentity(
            claims,
            SchemeName);

        var principal = new ClaimsPrincipal(identity);

        var ticket = new AuthenticationTicket(
            principal,
            SchemeName);

        return Task.FromResult(
            AuthenticateResult.Success(ticket));
    }

    private void AddValuesAsClaims(
        ICollection<Claim> claims,
        string headerName,
        string claimType)
    {
        if (!Context.Request.Headers.TryGetValue(
                headerName,
                out var values))
        {
            return;
        }

        foreach (var value in values
                     .SelectMany(header =>
                         header!
                             .Split(
                                 ',',
                                 StringSplitOptions
                                     .RemoveEmptyEntries
                                 | StringSplitOptions
                                     .TrimEntries)))
        {
            claims.Add(new Claim(claimType, value));
        }
    }
}