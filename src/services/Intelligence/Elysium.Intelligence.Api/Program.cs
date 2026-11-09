using Elysium.Intelligence.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIntelligenceInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "Elysium.Intelligence" }))
    .WithName("HealthCheck")
    .WithTags("Health");

app.Run();
