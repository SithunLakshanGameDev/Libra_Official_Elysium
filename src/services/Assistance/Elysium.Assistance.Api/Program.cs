using System.Text;
using System.Threading.RateLimiting;
using Elysium.Assistance.Api.Authentication;
using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Endpoints;
using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.AssistanceRequests.Escalations;
using Elysium.Assistance.Application.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Application.AssistanceRequests.Validation;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Infrastructure.AssistanceRequests;
using Elysium.Assistance.Infrastructure.IntegrationEvents;
using Elysium.Assistance.Infrastructure.Messaging;
using Elysium.Assistance.Infrastructure.Messaging.Consumers;
using Elysium.Assistance.Infrastructure.Persistence;
using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var assistanceConnectionString =
    builder.Configuration.GetConnectionString("AssistanceDatabase")
    ?? throw new InvalidOperationException("Connection string 'AssistanceDatabase' is not configured.");

builder.Services.AddDbContext<AssistanceDbContext>(options => options.UseSqlServer(assistanceConnectionString));
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddScoped<IAssistanceRequestLifecycleService,AssistanceRequestLifecycleService>();
builder.Services.AddValidatorsFromAssemblyContaining<SubmitAssistanceRequestRequestValidator>(); // Register FluentValidation validators
builder.Services.AddScoped<IAssistanceRequestRepository,AssistanceRequestRepository>();
builder.Services.AddScoped<IAssistanceRequestService,AssistanceRequestService>();
builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));
builder.Services.Configure<OutboxPublisherOptions>(builder.Configuration.GetSection(OutboxPublisherOptions.SectionName));
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<
    IClaimsTransformation,
    RolePermissionClaimsTransformation>();

var jwtKey = builder.Configuration["Jwt:Key"];
if (builder.Environment.IsDevelopment()
    && (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32))
{
    jwtKey =
        "DEV_ONLY_ASSISTANCE_JWT_SIGNING_KEY_32CHARS";
}

if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key must be configured (min 32 characters).");
}

var authenticationBuilder = builder.Services
    .AddAuthentication(options =>
    {
        if (builder.Environment.IsDevelopment())
        {
            options.DefaultAuthenticateScheme = "Smart";
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }
        else
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        }
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
    });

if (builder.Environment.IsDevelopment())
{
    authenticationBuilder
        .AddScheme<
            AuthenticationSchemeOptions,
            DevelopmentAuthenticationHandler>(
            DevelopmentAuthenticationHandler.SchemeName,
            _ => { })
        .AddPolicyScheme(
            "Smart",
            "JWT or Development authentication",
            options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    if (context.Request.Headers.ContainsKey("X-Test-User-Id"))
                    {
                        return DevelopmentAuthenticationHandler.SchemeName;
                    }

                    return JwtBearerDefaults.AuthenticationScheme;
                };
            });
}

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter(
        "public-emergency",
        limiterOptions =>
        {
            limiterOptions.PermitLimit = 10;
            limiterOptions.Window = TimeSpan.FromMinutes(1);
            limiterOptions.QueueProcessingOrder =
                QueueProcessingOrder.OldestFirst;
            limiterOptions.QueueLimit = 0;
        });
});
builder.Services.AddAuthorization(options =>
{
    options.AddPermissionPolicy(AssistancePolicies.Submit, AssistancePermissions.Submit);
    options.AddPermissionPolicy(AssistancePolicies.Read,AssistancePermissions.ReadOwn,AssistancePermissions.ReadScoped,AssistancePermissions.ReadAll);
    options.AddPermissionPolicy(AssistancePolicies.Assign, AssistancePermissions.Assign);
    options.AddPermissionPolicy(AssistancePolicies.ChangeStatus, AssistancePermissions.ChangeStatus);
    options.AddPermissionPolicy(AssistancePolicies.Close, AssistancePermissions.Close);
    options.AddPermissionPolicy(AssistancePolicies.Escalate, AssistancePermissions.Escalate);
    options.AddPermissionPolicy(AssistancePolicies.ResolveEscalation, AssistancePermissions.ResolveEscalation);
    options.AddPermissionPolicy(AssistancePolicies.CaptureAiRecommendation, AssistancePermissions.CaptureAiRecommendation);
    options.AddPermissionPolicy(AssistancePolicies.ReviewAiRecommendation, AssistancePermissions.ReviewAiRecommendation);
    options.AddPermissionPolicy(AssistancePolicies.ReadAiReviews,AssistancePermissions.ReadAiReviews,AssistancePermissions.ReadOwn,AssistancePermissions.ReadScoped,AssistancePermissions.ReadAll);
    options.AddPermissionPolicy(AssistancePolicies.ManageIncidents, AssistancePermissions.ManageIncidents);
    options.AddPermissionPolicy(AssistancePolicies.PublishAlerts, AssistancePermissions.PublishAlerts);
});

builder.Services.AddScoped<IAssistanceRequestEscalationService,AssistanceRequestEscalationService>();
builder.Services.AddScoped<IAssistanceRequestAiReviewService,AssistanceRequestAiReviewService>();
builder.Services.AddSingleton<IIntegrationEventSerializer,SystemTextJsonIntegrationEventSerializer>();
builder.Services.AddScoped<IOutboxPublisher,RabbitMqOutboxPublisher>();
builder.Services.AddHostedService<OutboxPublisherBackgroundService>();
builder.Services.AddMassTransit(
    configuration =>
    {
        configuration.UsingRabbitMq((context, rabbitMq) =>
        {
            var settings = context.GetRequiredService<IOptions<RabbitMqOptions>>();

            rabbitMq.Host(new Uri($"rabbitmq://{settings.Value.Host}:{settings.Value.Port}"),
                    host =>
                    {
                        host.Username(settings.Value.User);
                        host.Password(settings.Value.Password);
                    });

            rabbitMq.ReceiveEndpoint("assistance-ai-recommendations",endpoint =>
                    {
                        endpoint.ConfigureConsumer<
                            AIRecommendationGeneratedConsumer>(
                                context);
                    });
        });
        configuration.AddConsumer<AIRecommendationGeneratedConsumer>();
    });

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AssistanceDbContext>();
    await db.Database.MigrateAsync();

    if (!await db.Crises.AnyAsync())
    {
        var crisis = new Elysium.Assistance.Domain.Crises.Crisis(
            "Development Active Crisis",
            "Seeded active crisis for local guest emergency intake and assistance flows.",
            Elysium.Assistance.Domain.Crises.CrisisCategory.Other,
            Elysium.Assistance.Domain.Crises.CrisisSeverity.High,
            DateTime.UtcNow,
            Guid.Parse("11111111-1111-1111-1111-111111111111"));
        crisis.Activate();
        db.Crises.Add(crisis);
        await db.SaveChangesAsync();
    }

    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    const string headerName = "X-Correlation-Id";

    var correlationId =
        context.Request.Headers.TryGetValue(
            headerName,
            out var supplied)
        && !string.IsNullOrWhiteSpace(
            supplied.ToString())
            ? supplied.ToString()
            : Guid.NewGuid().ToString();

    context.Items["CorrelationId"] = correlationId;
    context.Response.Headers[headerName] = correlationId;
    await next();
});

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapAssistanceRequestEndpoints();
app.MapAssistanceRequestLifecycleEndpoints();
app.MapAssistanceRequestEscalationEndpoints();
app.MapAssistanceRequestAiReviewEndpoints();
app.MapPublicEmergencyRequestEndpoints();
app.MapIncidentEndpoints();
app.MapAlertEndpoints();
app.MapPublicEmergencyOpsEndpoints();

app.Run();