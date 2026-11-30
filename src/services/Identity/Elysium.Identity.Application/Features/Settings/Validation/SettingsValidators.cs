using FluentValidation;

namespace Elysium.Identity.Application.Features.Settings.Validation;

public sealed class UpdateUserProfileCommandValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.FullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Full name is required.")
            .Must(name => name!.Trim().Length >= SettingsRules.FullNameMinLength)
                .WithMessage($"Full name must be at least {SettingsRules.FullNameMinLength} characters.")
            .MaximumLength(SettingsRules.FullNameMaxLength)
                .WithMessage($"Full name must be {SettingsRules.FullNameMaxLength} characters or fewer.");

        RuleFor(x => x.ContactEmail)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(SettingsRules.EmailMaxLength)
                .WithMessage($"Contact email must be {SettingsRules.EmailMaxLength} characters or fewer.")
            .EmailAddress().WithMessage("Enter a valid contact email address.")
            .When(x => !string.IsNullOrWhiteSpace(x.ContactEmail));

        RuleFor(x => x.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(SettingsRules.PhoneMaxLength)
                .WithMessage($"Phone number must be {SettingsRules.PhoneMaxLength} characters or fewer.")
            .Matches(SettingsRules.PhonePattern).WithMessage("Enter a valid phone number, for example +94 77 123 4567.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.PreferredLanguage)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Preferred language is required.")
            .Must(language => SettingsRules.Languages.Contains(language!))
                .WithMessage("Choose a supported language.");
    }
}

public sealed class UpdateDisplayPreferencesCommandValidator : AbstractValidator<UpdateDisplayPreferencesCommand>
{
    public UpdateDisplayPreferencesCommandValidator()
    {
        RuleFor(x => x.Theme)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Theme is required.")
            .Must(theme => SettingsRules.Themes.Contains(theme!)).WithMessage("Choose light, dark or system.");

        RuleFor(x => x.TimeZone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Time zone is required.")
            .Must(SettingsRules.IsKnownTimeZone).WithMessage("Choose a valid IANA time zone, for example Asia/Colombo.");

        RuleFor(x => x.DateFormat)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Date format is required.")
            .Must(format => SettingsRules.DateFormats.Contains(format!)).WithMessage("Choose a supported date format.");
    }
}

public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Current password is required.")
            .MaximumLength(SettingsRules.PasswordMaxLength)
                .WithMessage($"Password must be {SettingsRules.PasswordMaxLength} characters or fewer.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(SettingsRules.PasswordMinLength)
                .WithMessage($"New password must be at least {SettingsRules.PasswordMinLength} characters.")
            .MaximumLength(SettingsRules.PasswordMaxLength)
                .WithMessage($"New password must be {SettingsRules.PasswordMaxLength} characters or fewer.")
            .Matches("[A-Z]").WithMessage("New password needs an uppercase letter.")
            .Matches("[a-z]").WithMessage("New password needs a lowercase letter.")
            .Matches("[0-9]").WithMessage("New password needs a number.")
            .Matches("[^A-Za-z0-9]").WithMessage("New password needs a symbol.")
            .NotEqual(x => x.CurrentPassword).WithMessage("New password must be different from the current password.");
    }
}
