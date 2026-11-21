using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .AiReviews.Validation;

public sealed class SubmitAiReviewRequestValidator
    : AbstractValidator<SubmitAiReviewRequest>
{
    public SubmitAiReviewRequestValidator()
    {
        RuleFor(request =>
                request.IntelligenceRecommendationId)
            .NotEmpty()
            .WithMessage(
                "Intelligence recommendation ID is required.");

        RuleFor(request =>
                request.IntelligenceRowVersion)
            .NotEmpty()
            .WithMessage(
                "Intelligence row version is required.")
            .Must(BeNonEmptyBase64)
            .WithMessage(
                "Intelligence row version must be " +
                "a valid non-empty Base64 value.");

        RuleFor(request =>
                request.AssistanceRequestRowVersion)
            .NotEmpty()
            .WithMessage(
                "Assistance request row version is required.")
            .Must(BeNonEmptyBase64)
            .WithMessage(
                "Assistance request row version must be " +
                "a valid non-empty Base64 value.");

        RuleFor(request => request.Decision)
            .NotEmpty()
            .WithMessage("Review decision is required.")
            .Must(BeValidDecision)
            .WithMessage(
                "Review decision must be Approved, " +
                "Modified, Rejected, or Deferred.");

        RuleFor(request => request.OverrideReason)
            .MaximumLength(
                AssistanceRequestAiReview
                    .MaxOverrideReasonLength)
            .When(request =>
                !string.IsNullOrWhiteSpace(
                    request.OverrideReason));

        RuleFor(request => request.ReviewNotes)
            .MaximumLength(
                AssistanceRequestAiReview
                    .MaxReviewNotesLength)
            .When(request =>
                !string.IsNullOrWhiteSpace(
                    request.ReviewNotes));

        RuleFor(request => request.OverrideReason)
            .NotEmpty()
            .When(request =>
                IsDecision(
                    request.Decision,
                    AiReviewDecision.Modified)
                || IsDecision(
                    request.Decision,
                    AiReviewDecision.Rejected))
            .WithMessage(
                "An override reason is required for " +
                "a Modified or Rejected decision.");

        RuleFor(request => request.ReviewNotes)
            .NotEmpty()
            .When(request =>
                IsDecision(
                    request.Decision,
                    AiReviewDecision.Deferred))
            .WithMessage(
                "Review notes are required for " +
                "a Deferred decision.");

        RuleFor(request => request)
            .Custom((request, context) =>
            {
                var isModified = IsDecision(
                    request.Decision,
                    AiReviewDecision.Modified);

                var hasModifiedValues =
                    request.ModifiedPriority.HasValue
                    || request.ModifiedCoordinatorUserId.HasValue;

                if (isModified && !hasModifiedValues)
                {
                    context.AddFailure(
                        nameof(request.Decision),
                        "A Modified decision must change " +
                        "the priority or coordinator.");
                }

                if (!isModified && hasModifiedValues)
                {
                    context.AddFailure(
                        nameof(request.Decision),
                        "Modified values are allowed only " +
                        "for a Modified decision.");
                }
            });

        RuleFor(request =>
                request.ModifiedCoordinatorUserId)
            .Must(id =>
                !id.HasValue
                || id.Value != Guid.Empty)
            .WithMessage(
                "Modified coordinator user ID " +
                "cannot be empty.");

        RuleFor(request => request.CorrelationId)
            .NotEmpty()
            .WithMessage("Correlation ID is required.")
            .MaximumLength(
                AssistanceRequestAiReview
                    .MaxCorrelationIdLength);
    }

    private static bool BeValidDecision(
        string decision)
    {
        return Enum.TryParse<AiReviewDecision>(
                   decision,
                   ignoreCase: true,
                   out var parsed)
               && Enum.IsDefined(parsed);
    }

    private static bool IsDecision(
        string decision,
        AiReviewDecision expected)
    {
        return Enum.TryParse<AiReviewDecision>(
                   decision,
                   ignoreCase: true,
                   out var parsed)
               && parsed == expected;
    }

    private static bool BeNonEmptyBase64(
        string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        try
        {
            return Convert.FromBase64String(value)
                .Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}