using Elysium.Assistance.Contracts.AssistanceRequests.Lifecycle;
using Elysium.Assistance.Application.Common;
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
            .MustBeRowVersion();
    }
}