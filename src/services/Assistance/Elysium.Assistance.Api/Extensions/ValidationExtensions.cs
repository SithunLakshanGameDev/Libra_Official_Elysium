using FluentValidation.Results;

namespace Elysium.Assistance.Api.Extensions;

internal static class ValidationExtensions
{
    public static Dictionary<string, string[]> ToErrorDictionary(
        this ValidationResult validationResult)
    {
        return validationResult.Errors
            .GroupBy(error => ToCamelCase(error.PropertyName))
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToArray());
    }

    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return propertyName;
        }

        return propertyName.Length == 1
            ? propertyName.ToLowerInvariant()
            : char.ToLowerInvariant(propertyName[0])
              + propertyName[1..];
    }
}