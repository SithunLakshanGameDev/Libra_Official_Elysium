using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var assistanceConnectionString =
    builder.Configuration.GetConnectionString("AssistanceDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'AssistanceDatabase' is not configured.");

builder.Services.AddDbContext<AssistanceDbContext>(options =>
    options.UseSqlServer(assistanceConnectionString));

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();//add healthchecks 

var app = builder.Build();

// Publish the OpenAPI document only in Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealthChecks("/health");

app.Run();