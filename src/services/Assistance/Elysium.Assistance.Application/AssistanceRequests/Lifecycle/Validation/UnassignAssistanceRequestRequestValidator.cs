using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.Common;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .Lifecycle.Validation;

public sealed class UnassignAssistanceRequestRequestValidator
    : AbstractValidator<UnassignAssistanceRequestRequest>
{
    public UnassignAssistanceRequestRequestValidator()
    {
        RuleFor(request => request.Reason)
            .NotEmpty()
            .WithMessage(
                "An unassignment reason is required.")
            .MaximumLength(1000)
            .WithMessage(
                "Unassignment reason must not exceed 1,000 characters.");

        RuleFor(request => request.RowVersion)
            .MustBeRowVersion();
    }
}