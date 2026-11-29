using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Infrastructure;
using Elysium.Operations.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---- JWT (tokens are issued by the Identity service; claims: "sub" and "role") ----
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key must be configured (min 32 characters).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // keep "sub" and "role" as-is
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.ManageShelterCatalog, p => p.RequireRole(Roles.ShelterCatalogManagers))
    .AddPolicy(Policies.ManageShelterOperations, p => p.RequireRole(Roles.ShelterOperationalRoles))
    .AddPolicy(Policies.ManageShelterAdministrators, p => p.RequireRole(Roles.ShelterAdministratorManagers))
    .AddPolicy(Policies.ReviewShelterHistory, p => p.RequireRole(Roles.ShelterReviewers))
    .AddPolicy(Policies.ManageVolunteers, p => p.RequireRole(Roles.VolunteerManagers));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Elysium Operations Service",
        Version = "v1",
        Description = "Shelters, capacity, occupancy, volunteers, skills, availability and task assignments."
    });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
        Description = "Paste a JWT. In Development, get one from GET /dev/token?role=ShelterAdministrator"
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
    });
});

builder.Services.AddOperationsInfrastructure(builder.Configuration);
builder.Services.AddOperationsApplication();

builder.Services.AddHealthChecks().AddDbContextCheck<OperationsDbContext>("operations-db");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider
        .GetRequiredService<OperationsDbContext>()
        .Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions()); // anonymous: 200 healthy / 503 DB down

// DEVELOPMENT ONLY: mint a test token so you can try the API before the Identity service exists.
if (app.Environment.IsDevelopment())
{
    app.MapGet("/dev/token", (string role, Guid? userId, IConfiguration cfg) =>
    {
        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: cfg["Jwt:Issuer"], audience: cfg["Jwt:Audience"],
            claims: [new Claim("sub", (userId ?? Guid.NewGuid()).ToString()), new Claim("role", role)],
            expires: DateTime.UtcNow.AddHours(2), signingCredentials: creds);
        return Results.Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }).AllowAnonymous();
}

app.Run();

public partial class Program { } // for integration tests
