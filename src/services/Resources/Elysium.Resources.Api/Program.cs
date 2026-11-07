using Elysium.Resources.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddResourcesInfrastructure(builder.Configuration);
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

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", service = "Elysium.Resources" }))
    .WithName("HealthCheck")
    .WithTags("Health");

app.Run();
