namespace Elysium.Identity.Application.Features.Settings;

/// <summary>
/// Allowed values and limits for user settings. The web client's Zod schemas mirror these
/// (src/web/elysium-web/src/features/settings/schemas/settingsSchemas.ts); change both together.
/// </summary>
public static class SettingsRules
{
    public const int FullNameMinLength = 2;
    public const int FullNameMaxLength = 200;
    public const int EmailMaxLength = 256;
    public const int PhoneMaxLength = 20;
    public const string PhonePattern = @"^\+?[0-9][0-9 ()-]{6,19}$";
    public const int TimeZoneMaxLength = 64;
    public const int PasswordMinLength = 12;
    public const int PasswordMaxLength = 128;

    public static IReadOnlyList<string> Languages { get; } = Array.AsReadOnly(new[] { "en", "si", "ta" });

    public static IReadOnlyList<string> Themes { get; } = Array.AsReadOnly(new[] { "light", "dark", "system" });

    public static IReadOnlyList<string> DateFormats { get; } =
        Array.AsReadOnly(new[] { "d MMM yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" });

    public const string DefaultLanguage = "en";
    public const string DefaultTheme = "system";
    public const string DefaultTimeZone = "Asia/Colombo";
    public const string DefaultDateFormat = "d MMM yyyy";

    public static bool IsKnownTimeZone(string? timeZone)
    {
        if (string.IsNullOrWhiteSpace(timeZone) || timeZone.Length > TimeZoneMaxLength)
        {
            return false;
        }

        if (string.Equals(timeZone, "UTC", StringComparison.Ordinal))
        {
            return true;
        }

        return timeZone.Contains('/') && TimeZoneInfo.TryFindSystemTimeZoneById(timeZone, out _);
    }
}
