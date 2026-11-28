using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.Common;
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
            .MustBeRowVersion();
    }
}