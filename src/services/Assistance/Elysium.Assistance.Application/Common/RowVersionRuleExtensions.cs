using FluentValidation;

namespace Elysium.Assistance.Application.Common;

public static class RowVersionRuleExtensions
{
    /// <summary>
    /// Requires a Base64 value that decodes to at least one byte.
    /// Empty values are left to <c>NotEmpty</c> so each rule reports once.
    /// </summary>
    public static IRuleBuilderOptions<T, string> MustBeNonEmptyBase64<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(IsNonEmptyBase64);
    }

    /// <summary>
    /// The standard optimistic-concurrency token rule: required and
    /// a valid non-empty Base64 value.
    /// </summary>
    public static IRuleBuilderOptions<T, string> MustBeRowVersion<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .WithMessage("Row version is required.")
            .MustBeNonEmptyBase64()
            .WithMessage("Row version must be a valid Base64 value.");
    }

    private static bool IsNonEmptyBase64(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        try
        {
            return Convert.FromBase64String(value).Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
