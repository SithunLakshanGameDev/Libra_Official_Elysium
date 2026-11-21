using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Elysium.Assistance.Application.AssistanceRequests.Validation;
using FluentValidation;
using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Infrastructure.AssistanceRequests;
using Elysium.Assistance.Api.Endpoints;
using Elysium.Assistance.Api.Authorization;
using Elysium.Assistance.Api.Authentication;
using Microsoft.AspNetCore.Authentication;
using Elysium.Assistance.Application.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.AssistanceRequests.Escalations;
using Elysium.Assistance.Application.AssistanceRequests.AiReviews;
using Elysium.Assistance.Application.Common;
using Elysium.Assistance.Infrastructure.IntegrationEvents;

var builder = WebApplication.CreateBuilder(args);
var assistanceConnectionString =
    builder.Configuration.GetConnectionString("AssistanceDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'AssistanceDatabase' is not configured.");

builder.Services.AddDbContext<AssistanceDbContext>(options =>
    options.UseSqlServer(assistanceConnectionString));
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddScoped<
    IAssistanceRequestLifecycleService,
    AssistanceRequestLifecycleService>();
builder.Services.AddValidatorsFromAssemblyContaining<
    SubmitAssistanceRequestRequestValidator>(); // Register FluentValidation validators
builder.Services.AddScoped<
    IAssistanceRequestRepository,
    AssistanceRequestRepository>();
builder.Services.AddScoped<
    IAssistanceRequestService,
    AssistanceRequestService>();
builder.Services.AddProblemDetails();
if (builder.Environment.IsDevelopment())
{
    builder.Services
        .AddAuthentication(
            DevelopmentAuthenticationHandler.SchemeName)
        .AddScheme<AuthenticationSchemeOptions,
            DevelopmentAuthenticationHandler>(
            DevelopmentAuthenticationHandler.SchemeName,
            _ =>
            {
            });
}
else
{
    throw new InvalidOperationException(
        "Production JWT authentication " +
        "has not been configured.");
}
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

builder.Services.AddScoped<
    IAssistanceRequestEscalationService,
    AssistanceRequestEscalationService>();
builder.Services.AddScoped<
    IAssistanceRequestAiReviewService,
    AssistanceRequestAiReviewService>();
builder.Services.AddSingleton<
    IIntegrationEventSerializer,
    SystemTextJsonIntegrationEventSerializer>();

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
    const string headerName =
        "X-Correlation-Id";

    var correlationId =
        context.Request.Headers.TryGetValue(
            headerName,
            out var supplied)
        && !string.IsNullOrWhiteSpace(
            supplied.ToString())
            ? supplied.ToString()
            : Guid.NewGuid().ToString();

    context.Items["CorrelationId"] =
        correlationId;

    context.Response.Headers[headerName] =
        correlationId;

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