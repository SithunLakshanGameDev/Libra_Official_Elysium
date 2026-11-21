using Elysium.Assistance.Contracts.AssistanceRequests.Escalations;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Escalations.Validation;

public sealed class
    ResolveAssistanceRequestEscalationRequestValidator
    : AbstractValidator<
        ResolveAssistanceRequestEscalationRequest>
{
    public ResolveAssistanceRequestEscalationRequestValidator()
    {
        RuleFor(request => request.Resolution)
            .NotEmpty()
            .WithMessage(
                "An escalation resolution is required.")
            .MaximumLength(1000)
            .WithMessage(
                "Escalation resolution must not exceed " +
                "1,000 characters.");
    }
}