using Elysium.Assistance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Elysium.Assistance.Application.AssistanceRequests.Validation;
using FluentValidation;
using Elysium.Assistance.Application.AssistanceRequests.Abstractions;
using Elysium.Assistance.Application.AssistanceRequests.Services;
using Elysium.Assistance.Infrastructure.AssistanceRequests;
using Elysium.Assistance.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var assistanceConnectionString =
    builder.Configuration.GetConnectionString("AssistanceDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'AssistanceDatabase' is not configured.");

builder.Services.AddDbContext<AssistanceDbContext>(options =>
    options.UseSqlServer(assistanceConnectionString));
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddValidatorsFromAssemblyContaining<
    SubmitAssistanceRequestRequestValidator>(); // Register FluentValidation validators
builder.Services.AddScoped<
    IAssistanceRequestRepository,
    AssistanceRequestRepository>();
builder.Services.AddScoped<
    IAssistanceRequestService,
    AssistanceRequestService>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();

// Publish the OpenAPI document only in Development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealthChecks("/health");
app.MapAssistanceRequestEndpoints();

app.Run();