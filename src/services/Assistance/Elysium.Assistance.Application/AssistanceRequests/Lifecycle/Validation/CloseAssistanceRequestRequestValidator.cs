using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;

public sealed class CloseAssistanceRequestRequestValidator
    : AbstractValidator<CloseAssistanceRequestRequest>
{
    public CloseAssistanceRequestRequestValidator()
    {
        RuleFor(request => request.ClosureReason)
            .NotEmpty()
            .WithMessage("A closure reason is required.")
            .MaximumLength(1000)
            .WithMessage(
                "Closure reason must not exceed 1,000 characters.");

        RuleFor(request => request.RowVersion)
            .NotEmpty()
            .WithMessage("Row version is required.")
            .Must(BeValidBase64)
            .WithMessage(
                "Row version must be a valid Base64 value.");
    }

    private static bool BeValidBase64(string rowVersion)
    {
        if (string.IsNullOrWhiteSpace(rowVersion))
        {
            return true;
        }

        try
        {
            return Convert.FromBase64String(rowVersion).Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}