using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Escalations.Validation;

public sealed class
    CreateAssistanceRequestEscalationRequestValidator
    : AbstractValidator<
        CreateAssistanceRequestEscalationRequest>
{
    public CreateAssistanceRequestEscalationRequestValidator()
    {
        RuleFor(request => request.Priority)
            .NotEmpty()
            .WithMessage(
                "Escalation priority is required.")
            .Must(BeValidPriority)
            .WithMessage(
                "Escalation priority must be High or Critical.");

        RuleFor(request => request.Reason)
            .NotEmpty()
            .WithMessage(
                "An escalation reason is required.")
            .MaximumLength(1000)
            .WithMessage(
                "Escalation reason must not exceed " +
                "1,000 characters.");
    }

    private static bool BeValidPriority(
        string priority)
    {
        return !string.IsNullOrWhiteSpace(priority)
            && Enum.TryParse<EscalationPriority>(
                priority,
                ignoreCase: true,
                out var parsedPriority)
            && Enum.IsDefined(parsedPriority);
    }
}