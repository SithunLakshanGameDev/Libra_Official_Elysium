using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Application.Common;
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
            .MustBeRowVersion();
    }

    private static bool BeValidStatus(string status)
    {
        return !string.IsNullOrWhiteSpace(status)
            && Enum.TryParse<AssistanceRequestStatus>(
                status,
                ignoreCase: true,
                out _);
    }
}