using Elysium.Identity.Application.Features.Settings;
using Elysium.Identity.Application.Features.Settings.Validation;
using FluentAssertions;

namespace Elysium.Identity.Tests.Features.Settings;

public class SettingsValidatorTests
{
    private readonly UpdateUserProfileCommandValidator _profile = new();
    private readonly UpdateDisplayPreferencesCommandValidator _preferences = new();
    private readonly ChangePasswordCommandValidator _password = new();

    [Fact]
    public void Profile_WithValidValues_Passes()
    {
        var result = _profile.Validate(new UpdateUserProfileCommand("Nimal Perera", "nimal@example.test", "+94 77 123 4567", "si"));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Profile_WithOptionalFieldsEmpty_Passes()
    {
        var result = _profile.Validate(new UpdateUserProfileCommand("Nimal Perera", "", null, "en"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(null, "FullName")]
    [InlineData(" a ", "FullName")]
    public void Profile_WithBadName_FailsOnFullName(string? fullName, string property)
    {
        var result = _profile.Validate(new UpdateUserProfileCommand(fullName, null, null, "en"));

        result.Errors.Should().ContainSingle(error => error.PropertyName == property);
    }

    [Fact]
    public void Profile_WithTooLongName_Fails()
    {
        var result = _profile.Validate(new UpdateUserProfileCommand(new string('a', 201), null, null, "en"));

        result.Errors.Should().ContainSingle(error => error.PropertyName == "FullName");
    }

    [Theory]
    [InlineData("not-an-email", null, "en", "ContactEmail")]
    [InlineData(null, "abc", "en", "PhoneNumber")]
    [InlineData(null, null, "fr", "PreferredLanguage")]
    [InlineData(null, null, null, "PreferredLanguage")]
    public void Profile_WithInvalidField_ReportsThatField(string? email, string? phone, string? language, string property)
    {
        var result = _profile.Validate(new UpdateUserProfileCommand("Nimal Perera", email, phone, language));

        result.Errors.Should().ContainSingle().Which.PropertyName.Should().Be(property);
    }

    [Theory]
    [InlineData("dark", "Asia/Colombo", "yyyy-MM-dd")]
    [InlineData("system", "UTC", "d MMM yyyy")]
    [InlineData("light", "Europe/London", "dd/MM/yyyy")]
    public void Preferences_WithSupportedValues_Pass(string theme, string timeZone, string format)
    {
        _preferences.Validate(new UpdateDisplayPreferencesCommand(theme, timeZone, format)).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("neon", "Asia/Colombo", "yyyy-MM-dd", "Theme")]
    [InlineData("dark", "Mars/Olympus", "yyyy-MM-dd", "TimeZone")]
    [InlineData("dark", "Asia/Colombo", "yyyy", "DateFormat")]
    [InlineData("dark", "", "yyyy-MM-dd", "TimeZone")]
    public void Preferences_WithUnsupportedValue_ReportsThatField(string theme, string timeZone, string format, string property)
    {
        var result = _preferences.Validate(new UpdateDisplayPreferencesCommand(theme, timeZone, format));

        result.Errors.Should().ContainSingle().Which.PropertyName.Should().Be(property);
    }

    [Fact]
    public void Password_WithStrongDifferentPassword_Passes()
    {
        _password.Validate(new ChangePasswordCommand("Old-Password-1", "New-Password-22")).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("short1A!")]
    [InlineData("alllowercase-123")]
    [InlineData("ALLUPPERCASE-123")]
    [InlineData("NoNumbersHere!!")]
    [InlineData("NoSymbols123456")]
    public void Password_WithWeakNewPassword_FailsOnNewPassword(string newPassword)
    {
        var result = _password.Validate(new ChangePasswordCommand("Old-Password-1", newPassword));

        result.Errors.Should().NotBeEmpty().And.OnlyContain(error => error.PropertyName == "NewPassword");
    }

    [Fact]
    public void Password_SameAsCurrent_Fails()
    {
        var result = _password.Validate(new ChangePasswordCommand("Same-Password-1", "Same-Password-1"));

        result.Errors.Should().ContainSingle().Which.ErrorMessage.Should().Contain("different");
    }

    [Fact]
    public void Password_WithoutCurrent_Fails()
    {
        var result = _password.Validate(new ChangePasswordCommand(null, "New-Password-22"));

        result.Errors.Should().Contain(error => error.PropertyName == "CurrentPassword");
    }

    [Fact]
    public void Result_FromValidation_UsesCamelCaseKeys()
    {
        var validation = _profile.Validate(new UpdateUserProfileCommand(null, null, null, "en"));

        var result = SettingsResult<SettingsUnit>.Invalid(validation);

        result.Outcome.Should().Be(SettingsOutcome.ValidationFailed);
        result.Errors.Should().ContainKey("fullName");
    }
}
