using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Infrastructure.Authentication;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Elysium.Identity.Tests;

public class RegistrationServiceTests
{
    private static (IdentityDbContext Db, SqliteConnection Connection) CreateSqliteDb()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new IdentityDbContext(options);
        db.Database.EnsureCreated();
        return (db, connection);
    }

    private static UserManager<ApplicationUser> CreateUserManagerSubstitute() =>
        Substitute.For<UserManager<ApplicationUser>>(
            Substitute.For<IUserStore<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Substitute.For<IServiceProvider>(),
            NullLogger<UserManager<ApplicationUser>>.Instance);

    private static IOptions<JwtOptions> JwtOptions() =>
        Options.Create(new JwtOptions
        {
            Issuer = "Elysium.Tests",
            Audience = "Elysium.Tests",
            SigningKey = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(
                    "TestOnlySigningKey-NotForProduction-123456789!")),
            AccessTokenMinutes = 15
        });

    [Fact]
    public async Task RegisterCitizen_AlwaysAssignsCitizenRole()
    {
        var (db, connection) = CreateSqliteDb();
        await using var _ = db;
        await using var __ = connection;

        var users = CreateUserManagerSubstitute();

        users.FindByEmailAsync(Arg.Any<string>())
            .Returns(Task.FromResult<ApplicationUser?>(null));

        users.CreateAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>())
            .Returns(call =>
            {
                var user = call.ArgAt<ApplicationUser>(0);
                user.Id = Guid.NewGuid().ToString("N");
                return Task.FromResult(IdentityResult.Success);
            });

        string? assignedRole = null;
        users.AddToRoleAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>())
            .Returns(call =>
            {
                assignedRole = call.ArgAt<string>(1);
                return Task.FromResult(IdentityResult.Success);
            });

        // Force token issuance to stop before refresh-token persistence so this
        // unit test focuses on role assignment rather than JWT storage.
        users.GetSecurityStampAsync(Arg.Any<ApplicationUser>())
            .Returns(string.Empty);

        var service = new IdentityAuthenticationService(users, db, JwtOptions());

        var result = await service.RegisterCitizenAsync(
            "New Citizen",
            "new.citizen@example.test",
            "Complex-Passw0rd!",
            CancellationToken.None);

        Assert.False(result.Conflict);
        Assert.Equal(IdentityRoles.Citizen, assignedRole);
        await users.Received(1).CreateAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>());
        await users.Received(1).AddToRoleAsync(
            Arg.Any<ApplicationUser>(),
            IdentityRoles.Citizen);
        await users.DidNotReceive().AddToRoleAsync(
            Arg.Any<ApplicationUser>(),
            Arg.Is<string>(role => role != IdentityRoles.Citizen));
    }

    [Fact]
    public async Task RegisterCitizen_WhenEmailExists_ReturnsGenericConflict()
    {
        await using var db = new IdentityDbContext(
            new DbContextOptionsBuilder<IdentityDbContext>().Options);

        var users = CreateUserManagerSubstitute();
        users.FindByEmailAsync(Arg.Any<string>())
            .Returns(Task.FromResult<ApplicationUser?>(new ApplicationUser
            {
                Email = "taken@example.test",
                UserName = "taken@example.test",
                FullName = "Existing"
            }));

        var service = new IdentityAuthenticationService(users, db, JwtOptions());
        var result = await service.RegisterCitizenAsync(
            "Someone",
            "taken@example.test",
            "Complex-Passw0rd!");

        Assert.True(result.Conflict);
        Assert.Null(result.Tokens);
        Assert.Contains("unavailable", result.Error, StringComparison.OrdinalIgnoreCase);
        await users.DidNotReceive().CreateAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>());
    }
}
