using FluentValidation.Results;

namespace Elysium.Identity.Application.Features.Settings;

public enum SettingsOutcome
{
    Success,
    NotFound,
    ValidationFailed,
    InvalidState
}

/// <summary>Outcome of a settings operation; the API maps it to 200/204, 404, 400 or 422.</summary>
public sealed class SettingsResult<T>
{
    private SettingsResult(
        SettingsOutcome outcome,
        T? value,
        IReadOnlyDictionary<string, string[]>? errors,
        string? detail)
    {
        Outcome = outcome;
        Value = value;
        Errors = errors ?? new Dictionary<string, string[]>();
        Detail = detail;
    }

    public SettingsOutcome Outcome { get; }

    public T? Value { get; }

    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public string? Detail { get; }

    public static SettingsResult<T> Success(T value) => new(SettingsOutcome.Success, value, null, null);

    public static SettingsResult<T> NotFound() => new(SettingsOutcome.NotFound, default, null, null);

    public static SettingsResult<T> InvalidState(string detail) =>
        new(SettingsOutcome.InvalidState, default, null, detail);

    public static SettingsResult<T> Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(SettingsOutcome.ValidationFailed, default, errors, null);

    public static SettingsResult<T> Invalid(ValidationResult validation) =>
        Invalid(validation.Errors
            .GroupBy(error => ToCamelCase(error.PropertyName))
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).Distinct().ToArray()));

    private static string ToCamelCase(string name) =>
        string.IsNullOrEmpty(name) ? name : char.ToLowerInvariant(name[0]) + name[1..];
}

/// <summary>Marker value for operations that return no body.</summary>
public readonly record struct SettingsUnit
{
    public static SettingsUnit Value => default;
}
