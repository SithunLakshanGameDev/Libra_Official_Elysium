using Elysium.Assistance.Contracts.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests.Validation;

public sealed class ListAssistanceRequestsRequestValidator
    : AbstractValidator<ListAssistanceRequestsRequest>
{
    public ListAssistanceRequestsRequestValidator()
    {
        RuleFor(request => request.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page number must be at least 1.");

        RuleFor(request => request.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(request => request.CrisisId)
            .Must(id => id is null || id.Value != Guid.Empty)
            .WithMessage("Crisis ID must be a valid identifier.");

        RuleFor(request => request.RequestType)
            .MaximumLength(100)
            .When(request =>
                !string.IsNullOrWhiteSpace(request.RequestType))
            .WithMessage(
                "Request type must not exceed 100 characters.");

        RuleFor(request => request.Status)
            .Must(status =>
                string.IsNullOrWhiteSpace(status)
                || Enum.TryParse<AssistanceRequestStatus>(
                    status,
                    ignoreCase: true,
                    out _))
            .WithMessage(
                "Status must be a valid assistance request status.");
    }
}