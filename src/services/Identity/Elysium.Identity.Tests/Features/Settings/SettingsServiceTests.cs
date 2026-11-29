using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Application.Features.Settings.Validation;
using Elysium.Identity.Infrastructure.Features.Settings.Persistence;
using Elysium.Identity.Infrastructure.Features.Settings.Services;
using Elysium.Identity.Infrastructure.Identity;
using Elysium.Identity.Infrastructure.Persistence;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Elysium.Identity.Tests.Features.Settings;

/// <summary>Runs the real settings services against an in-memory SQLite copy of the Identity schema.</summary>
public sealed class SettingsServiceTests : IAsyncLifetime
{
    private const string Password = "Original-Pass-1";

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private ServiceProvider _provider = null!;
    private AsyncServiceScope _scope;

    private UserManager<ApplicationUser> Users => _scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    private IdentityDbContext IdentityDb => _scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    private SettingsDbContext SettingsDb => _scope.ServiceProvider.GetRequiredService<SettingsDbContext>();

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<IdentityDbContext>(options => options.UseSqlite(_connection));
        services.AddDbContext<SettingsDbContext>(options => options.UseSqlite(_connection));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<IdentityDbContext>();
        services.AddValidatorsFromAssemblyContaining<UpdateUserProfileCommandValidator>();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IUserProfileSettingsService, UserProfileSettingsService>();
        services.AddScoped<IDisplayPreferencesService, DisplayPreferencesService>();
        services.AddScoped<IPasswordChangeService, PasswordChangeService>();
        services.AddScoped<IUserSessionService, UserSessionService>();

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateAsyncScope();

        await IdentityDb.Database.EnsureCreatedAsync();
        await SqliteSettingsSchema.CreateAsync(SettingsDb);
    }

    public async Task DisposeAsync()
    {
        await _scope.DisposeAsync();
        await _provider.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Profile_WithoutSavedSettings_ReturnsDefaults()
    {
        var user = await CreateUserAsync();

        var result = await Service<IUserProfileSettingsService>().GetAsync(user.Id);

        result.Outcome.Should().Be(SettingsOutcome.Success);
        result.Value!.FullName.Should().Be("Test Citizen");
        result.Value.LoginEmail.Should().Be(user.Email);
        result.Value.PreferredLanguage.Should().Be(SettingsRules.DefaultLanguage);
        result.Value.UpdatedAtUtc.Should().BeNull();
    }

    [Fact]
    public async Task Profile_Update_PersistsWithoutRotatingSecurityStamp()
    {
        var user = await CreateUserAsync();
        var stampBefore = user.SecurityStamp;

        var result = await Service<IUserProfileSettingsService>().UpdateAsync(
            user.Id,
            new UpdateUserProfileCommand("  Nimal Perera ", "contact@example.test", "+94 77 123 4567", "ta"));

        result.Outcome.Should().Be(SettingsOutcome.Success);
        result.Value!.FullName.Should().Be("Nimal Perera");

        var reloaded = await Users.FindByIdAsync(user.Id);
        reloaded!.FullName.Should().Be("Nimal Perera");
        reloaded.PhoneNumber.Should().Be("+94 77 123 4567");
        reloaded.Email.Should().Be(user.Email, "the sign-in email is never changed by settings");
        reloaded.SecurityStamp.Should().Be(stampBefore);

        var stored = await SettingsDb.UserProfileSettings.AsNoTracking().SingleAsync(x => x.UserId == user.Id);
        stored.ContactEmail.Should().Be("contact@example.test");
        stored.PreferredLanguage.Should().Be("ta");
    }

    [Fact]
    public async Task Profile_UpdateWithInvalidCommand_ReturnsValidationErrors()
    {
        var user = await CreateUserAsync();

        var result = await Service<IUserProfileSettingsService>().UpdateAsync(
            user.Id,
            new UpdateUserProfileCommand("", "bad", null, "en"));

        result.Outcome.Should().Be(SettingsOutcome.ValidationFailed);
        result.Errors.Keys.Should().BeEquivalentTo("fullName", "contactEmail");
        (await SettingsDb.UserProfileSettings.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Profile_ForInactiveUser_IsNotFound()
    {
        var user = await CreateUserAsync(isActive: false);

        var result = await Service<IUserProfileSettingsService>().GetAsync(user.Id);

        result.Outcome.Should().Be(SettingsOutcome.NotFound);
    }

    [Fact]
    public async Task Preferences_UpsertTwice_KeepsOneRow()
    {
        var user = await CreateUserAsync();
        var service = Service<IDisplayPreferencesService>();

        (await service.GetAsync(user.Id)).Value!.Theme.Should().Be(SettingsRules.DefaultTheme);

        await service.UpdateAsync(user.Id, new UpdateDisplayPreferencesCommand("dark", "Asia/Colombo", "yyyy-MM-dd"));
        var second = await service.UpdateAsync(user.Id, new UpdateDisplayPreferencesCommand("light", "UTC", "dd/MM/yyyy"));

        second.Value.Should().BeEquivalentTo(new { Theme = "light", TimeZone = "UTC", DateFormat = "dd/MM/yyyy" });
        (await SettingsDb.UserDisplayPreferences.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task PasswordChange_WithWrongCurrentPassword_IsInvalidStateAndCountsFailure()
    {
        var user = await CreateUserAsync();

        var result = await Service<IPasswordChangeService>().ChangeAsync(
            user.Id,
            new ChangePasswordCommand("Wrong-Pass-123", "Brand-New-Pass-2"));

        result.Outcome.Should().Be(SettingsOutcome.InvalidState);
        result.Detail.Should().Be("The current password is incorrect.");
        (await Users.GetAccessFailedCountAsync((await Users.FindByIdAsync(user.Id))!)).Should().Be(1);
    }

    [Fact]
    public async Task PasswordChange_Succeeds_RotatesStampAndRevokesAllRefreshTokens()
    {
        var user = await CreateUserAsync();
        var stampBefore = user.SecurityStamp!;
        await AddTokenAsync(user.Id, Guid.NewGuid(), stampBefore);
        await AddTokenAsync(user.Id, Guid.NewGuid(), stampBefore);

        var result = await Service<IPasswordChangeService>().ChangeAsync(
            user.Id,
            new ChangePasswordCommand(Password, "Brand-New-Pass-2"));

        result.Outcome.Should().Be(SettingsOutcome.Success);
        var reloaded = (await Users.FindByIdAsync(user.Id))!;
        reloaded.SecurityStamp.Should().NotBe(stampBefore);
        (await Users.CheckPasswordAsync(reloaded, "Brand-New-Pass-2")).Should().BeTrue();
        (await IdentityDb.RefreshTokens.AsNoTracking().CountAsync(x => x.RevokedAtUtc == null)).Should().Be(0);
    }

    [Fact]
    public async Task Sessions_ListOnlyActiveFamilies_AndMarkCurrent()
    {
        var user = await CreateUserAsync();
        var stamp = user.SecurityStamp!;
        var current = Guid.NewGuid();
        var other = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        await AddTokenAsync(user.Id, current, stamp, createdAt: now.AddHours(-5), revokedAt: now.AddHours(-1));
        await AddTokenAsync(user.Id, current, stamp, createdAt: now.AddHours(-1));
        await AddTokenAsync(user.Id, other, stamp, createdAt: now.AddHours(-2));
        await AddTokenAsync(user.Id, Guid.NewGuid(), stamp, createdAt: now.AddDays(-8), expiresAt: now.AddDays(-1));
        await AddTokenAsync(user.Id, Guid.NewGuid(), "stale-stamp", createdAt: now.AddHours(-3));

        var result = await Service<IUserSessionService>().ListAsync(user.Id, current);

        result.Outcome.Should().Be(SettingsOutcome.Success);
        result.Value.Should().HaveCount(2);
        result.Value![0].SessionId.Should().Be(current);
        result.Value[0].IsCurrent.Should().BeTrue();
        result.Value[0].StartedAtUtc.Should().BeCloseTo(now.AddHours(-5), TimeSpan.FromSeconds(1));
        result.Value[1].SessionId.Should().Be(other);
        result.Value[1].IsCurrent.Should().BeFalse();
    }

    [Fact]
    public async Task Sessions_RevokeAll_RevokesTokensAndRotatesStamp()
    {
        var user = await CreateUserAsync();
        var stampBefore = user.SecurityStamp!;
        await AddTokenAsync(user.Id, Guid.NewGuid(), stampBefore);

        var otherUser = await CreateUserAsync();
        await AddTokenAsync(otherUser.Id, Guid.NewGuid(), otherUser.SecurityStamp!);

        var service = Service<IUserSessionService>();
        var result = await service.RevokeAllAsync(user.Id);

        result.Outcome.Should().Be(SettingsOutcome.Success);
        (await Users.FindByIdAsync(user.Id))!.SecurityStamp.Should().NotBe(stampBefore);
        (await IdentityDb.RefreshTokens.AsNoTracking().CountAsync(x => x.UserId == user.Id && x.RevokedAtUtc == null))
            .Should().Be(0);
        (await IdentityDb.RefreshTokens.AsNoTracking().CountAsync(x => x.UserId == otherUser.Id && x.RevokedAtUtc == null))
            .Should().Be(1, "other accounts' sessions are untouched");
        (await service.ListAsync(user.Id, null)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task DeletingUser_CascadesToSettingsRows()
    {
        var user = await CreateUserAsync();
        await Service<IDisplayPreferencesService>().UpdateAsync(
            user.Id,
            new UpdateDisplayPreferencesCommand("dark", "UTC", "yyyy-MM-dd"));

        (await Users.DeleteAsync((await Users.FindByIdAsync(user.Id))!)).Succeeded.Should().BeTrue();

        (await SettingsDb.UserDisplayPreferences.AsNoTracking().CountAsync()).Should().Be(0);
    }

    private T Service<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();

    private async Task<ApplicationUser> CreateUserAsync(bool isActive = true)
    {
        var email = Guid.NewGuid().ToString("N") + "@example.test";
        var user = new ApplicationUser { UserName = email, Email = email, FullName = "Test Citizen", IsActive = isActive };
        (await Users.CreateAsync(user, Password)).Succeeded.Should().BeTrue();
        return user;
    }

    private async Task AddTokenAsync(
        string userId,
        Guid familyId,
        string stamp,
        DateTimeOffset? createdAt = null,
        DateTimeOffset? expiresAt = null,
        DateTimeOffset? revokedAt = null)
    {
        // Raw insert: SQLite cannot generate the SQL Server rowversion column that IdentityDbContext expects.
        var created = createdAt ?? DateTimeOffset.UtcNow;
        var expires = expiresAt ?? created.AddDays(7);
        var hash = Convert.ToHexString(Guid.NewGuid().ToByteArray());
        var rowVersion = new byte[] { 1 };

        await IdentityDb.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "RefreshTokens"
                ("Id", "UserId", "TokenHash", "FamilyId", "CreatedAtUtc", "ExpiresAtUtc", "RevokedAtUtc", "SecurityStamp", "RowVersion")
            VALUES ({Guid.NewGuid()}, {userId}, {hash}, {familyId}, {created}, {expires}, {revokedAt}, {stamp}, {rowVersion})
            """);
    }
}
