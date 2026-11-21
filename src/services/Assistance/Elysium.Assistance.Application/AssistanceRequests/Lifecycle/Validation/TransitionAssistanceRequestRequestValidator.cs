using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Domain.AssistanceRequests;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;

public sealed class TransitionAssistanceRequestRequestValidator
    : AbstractValidator<TransitionAssistanceRequestRequest>
{
    public TransitionAssistanceRequestRequestValidator()
    {
        RuleFor(request => request.TargetStatus)
            .NotEmpty()
            .WithMessage("Target status is required.")
            .Must(BeValidStatus)
            .WithMessage(
                "Target status must be a valid assistance-request status.");

        RuleFor(request => request.Reason)
            .MaximumLength(1000)
            .When(request =>
                !string.IsNullOrWhiteSpace(request.Reason))
            .WithMessage(
                "Transition reason must not exceed 1,000 characters.");

        RuleFor(request => request.RowVersion)
            .NotEmpty()
            .WithMessage("Row version is required.")
            .Must(BeValidBase64)
            .WithMessage(
                "Row version must be a valid Base64 value.");
    }

    private static bool BeValidStatus(string status)
    {
        return !string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<AssistanceRequestStatus>(
                status,
                ignoreCase: true,
                out _);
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