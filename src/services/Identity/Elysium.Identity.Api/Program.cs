using System.Threading.RateLimiting;
using Elysium.Identity.Infrastructure;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Api.Authorization;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Api.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// Configure standard error responses.
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var problem = context.ProblemDetails;

        problem.Instance = context.HttpContext.Request.Path.Value;

        problem.Extensions["correlationId"] =
            context.HttpContext.Items[
                CorrelationIdMiddleware.ItemKey]?.ToString();

        if (problem.Status == StatusCodes.Status401Unauthorized)
        {
            problem.Title = "Authentication is required.";
            problem.Detail = "Provide a valid access token.";
        }
        else if (problem.Status == StatusCodes.Status403Forbidden)
        {
            problem.Title = "You do not have permission.";
            problem.Detail = "Your account cannot perform this operation.";
        }
        else if (problem.Status >= 500)
        {
            problem.Title = "An unexpected error occurred.";
            problem.Detail = "Please try again later.";
        }
    };
});

// Configure safe, field-specific validation errors.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => new[]
                    {
                        "The value is missing or invalid."
                    });

            var problem = new ValidationProblemDetails(errors)
            {
                Type = "https://docs.elysium.local/problems/validation",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Correct the highlighted fields and retry.",
                Instance = context.HttpContext.Request.Path.Value
            };

            problem.Extensions["correlationId"] =
                context.HttpContext.Items[
                    CorrelationIdMiddleware.ItemKey]?.ToString();

            var response = new BadRequestObjectResult(problem);
            response.ContentTypes.Add("application/problem+json");

            return response;
        };
    });

builder.Services.AddOpenApi(options => options.AddDocumentTransformer<
    Elysium.Identity.Api.Authentication.BearerDocumentTransformer>());
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(OrganisationPolicies.Read, policy => policy.RequireAuthenticatedUser()
        .AddRequirements(new OrganisationRequirement(false)));
    options.AddPolicy(OrganisationPolicies.Manage, policy => policy.RequireAuthenticatedUser()
        .AddRequirements(new OrganisationRequirement(true)));
});
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    OrganisationAuthorizationHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSettingsFeature(builder.Configuration);
builder.Services.AddDataProtection();

new IdentityBuilder(
    typeof(ApplicationUser),
    typeof(IdentityRole),
    builder.Services)
    .AddDefaultTokenProviders();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var app = builder.Build();

// Create the correlation ID before error handling runs.
app.UseMiddleware<CorrelationIdMiddleware>();

// Return safe error responses instead of exception details.
app.UseExceptionHandler();
app.UseStatusCodePages();

// Apply migrations and seed development data.
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();

    await scope.ServiceProvider
        .GetRequiredService<IdentityDbContext>()
        .Database.MigrateAsync();
    await scope.ServiceProvider
        .GetRequiredService<SettingsDbContext>()
        .Database.MigrateAsync();

    var seeder = scope.ServiceProvider
        .GetRequiredService<IdentitySeeder>();

    await seeder.SeedRolesAsync();
    await seeder.SeedDemoAccountsAsync();
}

// Enable development API documentation.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Elysium Identity API v1");
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program
{
}