using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;

public sealed class AssignAssistanceRequestRequestValidator
    : AbstractValidator<AssignAssistanceRequestRequest>
{
    public AssignAssistanceRequestRequestValidator()
    {
        RuleFor(request => request.CoordinatorUserId)
            .NotEmpty()
            .WithMessage(
                "Coordinator user ID is required.");

        RuleFor(request => request.Reason)
            .MaximumLength(500)
            .When(request =>
                !string.IsNullOrWhiteSpace(request.Reason))
            .WithMessage(
                "Assignment reason must not exceed 500 characters.");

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