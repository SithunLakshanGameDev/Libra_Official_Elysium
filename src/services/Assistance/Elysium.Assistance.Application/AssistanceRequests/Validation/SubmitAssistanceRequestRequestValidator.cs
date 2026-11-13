using Elysium.Assistance.Contracts.AssistanceRequests;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests.Validation;

public sealed class SubmitAssistanceRequestRequestValidator
    : AbstractValidator<SubmitAssistanceRequestRequest>
{
    public SubmitAssistanceRequestRequestValidator()
    {
        RuleFor(request => request.CrisisId)
            .NotEmpty()
            .WithMessage("Crisis ID is required.");

        RuleFor(request => request.OperationalAreaId)
            .Must(id => id is null || id.Value != Guid.Empty)
            .WithMessage(
                "Operational area ID must be a valid identifier.");

        RuleFor(request => request.RequestType)
            .NotEmpty()
            .WithMessage("Request type is required.")
            .MaximumLength(100)
            .WithMessage(
                "Request type must not exceed 100 characters.");

        RuleFor(request => request.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MinimumLength(20)
            .WithMessage(
                "Description must contain at least 20 characters.")
            .MaximumLength(2000)
            .WithMessage(
                "Description must not exceed 2,000 characters.");

        RuleFor(request => request.PeopleAffected)
            .InclusiveBetween(1, 100_000)
            .WithMessage(
                "People affected must be between 1 and 100,000.");

        RuleFor(request => request.Evidence)
            .Must(evidence =>
                evidence is null || evidence.Count <= 10)
            .WithMessage(
                "A maximum of 10 evidence metadata records is permitted.");

        RuleForEach(request => request.Evidence!)
            .SetValidator(new EvidenceMetadataRequestValidator())
            .When(request => request.Evidence is not null);
    }
}