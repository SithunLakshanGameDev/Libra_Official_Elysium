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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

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
if (builder.Environment.IsDevelopment())
{ builder.Services.AddAuthentication(DevelopmentAuthenticationHandler.SchemeName).AddScheme<AuthenticationSchemeOptions, DevelopmentAuthenticationHandler>(DevelopmentAuthenticationHandler.SchemeName, _ => { }); }
else
{ throw new InvalidOperationException("Production JWT authentication " + "has not been configured."); }
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        AssistancePolicies.Submit,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim(
                AssistanceClaimTypes.Permission,
                AssistancePermissions.Submit);
        });

    options.AddPolicy(
        AssistancePolicies.Read,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
                context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadOwn)
                || context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadScoped)
                || context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadAll));
        });

    options.AddPolicy(
    AssistancePolicies.Assign,
    policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim(
            AssistanceClaimTypes.Permission,
            AssistancePermissions.Assign);
    });

    options.AddPolicy(
        AssistancePolicies.ChangeStatus,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim(
                AssistanceClaimTypes.Permission,
                AssistancePermissions.ChangeStatus);
        });

    options.AddPolicy(
        AssistancePolicies.Close,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim(
                AssistanceClaimTypes.Permission,
                AssistancePermissions.Close);
        });

    options.AddPolicy(
    AssistancePolicies.Escalate,
    policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim(
            AssistanceClaimTypes.Permission,
            AssistancePermissions.Escalate);
    });

    options.AddPolicy(
        AssistancePolicies.ResolveEscalation,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim(
                AssistanceClaimTypes.Permission,
                AssistancePermissions.ResolveEscalation);
        });

    options.AddPolicy(
    AssistancePolicies.CaptureAiRecommendation,
    policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim(
            AssistanceClaimTypes.Permission,
            AssistancePermissions
                .CaptureAiRecommendation);
    });

    options.AddPolicy(
        AssistancePolicies.ReviewAiRecommendation,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim(
                AssistanceClaimTypes.Permission,
                AssistancePermissions
                    .ReviewAiRecommendation);
        });

    options.AddPolicy(
        AssistancePolicies.ReadAiReviews,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
                context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadAiReviews)
                || context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadOwn)
                || context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadScoped)
                || context.User.HasClaim(
                    AssistanceClaimTypes.Permission,
                    AssistancePermissions.ReadAll));
        });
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

// Publish the OpenAPI document only in Development.
if (app.Environment.IsDevelopment())
{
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

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapAssistanceRequestEndpoints();
app.MapAssistanceRequestLifecycleEndpoints();
app.MapAssistanceRequestEscalationEndpoints();
app.MapAssistanceRequestAiReviewEndpoints();

app.Run();