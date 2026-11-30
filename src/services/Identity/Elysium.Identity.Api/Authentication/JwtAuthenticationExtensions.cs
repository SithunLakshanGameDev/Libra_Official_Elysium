using Elysium.Identity.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Elysium.Identity.Api.Authentication;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = ResolveJwtOptions(configuration);

        if (string.IsNullOrWhiteSpace(settings.Issuer) ||
            string.IsNullOrWhiteSpace(settings.Audience))
        {
            throw new InvalidOperationException(
                "JWT issuer and audience must be configured.");
        }

        byte[] signingKey = JwtSigningKey.Resolve(settings.SigningKey);

        if (settings.AccessTokenMinutes is < 1 or > 30)
        {
            throw new InvalidOperationException(
                "JWT access-token lifetime must be between 1 and 30 minutes.");
        }

        services.Configure<JwtOptions>(options =>
        {
            options.Issuer = settings.Issuer;
            options.Audience = settings.Audience;
            options.SigningKey = settings.SigningKey;
            options.AccessTokenMinutes = settings.AccessTokenMinutes;
        });

        services.AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userId = context.Principal?.FindFirst("sub")?.Value;
                        var stamp = context.Principal?.FindFirst("security_stamp")?.Value;
                        var session = context.Principal?.FindFirst("sid")?.Value;
                        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(stamp) ||
                            !Guid.TryParse(session, out var familyId) || familyId == Guid.Empty)
                        {
                            context.Fail("Invalid session.");
                            return;
                        }
                        var validator = context.HttpContext.RequestServices.GetRequiredService<
                            Elysium.Identity.Application.Authentication.IAccessSessionValidator>();
                        if (!await validator.IsValidAsync(userId, familyId, stamp,
                                context.HttpContext.RequestAborted))
                            context.Fail("Session has ended.");
                    }
                };
                options.MapInboundClaims = false;
                options.SaveToken = false;
                options.IncludeErrorDetails = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,

                        ValidateAudience = true,
                        ValidAudience = settings.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey =
                            new SymmetricSecurityKey(signingKey),

                        RequireSignedTokens = true,
                        RequireExpirationTime = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),

                        ValidAlgorithms =
                            new[] { SecurityAlgorithms.HmacSha256 },

                        NameClaimType = "sub",
                        RoleClaimType = "role"
                    };
            });

        services.AddAuthorization();

        return services;
    }

    private static JwtOptions ResolveJwtOptions(IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()
            ?? new JwtOptions();

        settings.Issuer = FirstNonEmpty(
            settings.Issuer,
            configuration["JWT_ISSUER"]);
        settings.Audience = FirstNonEmpty(
            settings.Audience,
            configuration["JWT_AUDIENCE"]);
        settings.SigningKey = FirstNonEmpty(
            settings.SigningKey,
            configuration["JWT_SIGNING_KEY"]);

        if (settings.AccessTokenMinutes == 0)
        {
            settings.AccessTokenMinutes = 15;
        }

        return settings;
    }

    private static string FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))
            ?? string.Empty;
}