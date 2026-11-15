using System.Text.Json.Serialization;
using Elysium.Intelligence.Api;
using Elysium.Intelligence.Api.Recommendations;
using Elysium.Intelligence.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIntelligenceInfrastructure(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(correlationId))
    {
        correlationId = Guid.NewGuid().ToString();
    }

    context.Items["CorrelationId"] = correlationId;
    context.Response.Headers["X-Correlation-Id"] = correlationId;
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "Elysium.Intelligence" }))
    .WithName("HealthCheck")
    .WithTags("Health");

app.MapRecommendationEndpoints();
app.MapIntelligenceEndpoints();

app.Run();

public partial class Program;
