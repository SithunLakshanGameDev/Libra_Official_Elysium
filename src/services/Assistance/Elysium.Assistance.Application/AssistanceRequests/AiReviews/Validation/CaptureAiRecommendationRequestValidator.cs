using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using FluentValidation;

namespace Elysium.Assistance.Application.AssistanceRequests
    .AiReviews.Validation;

public sealed class CaptureAiRecommendationRequestValidator
    : AbstractValidator<CaptureAiRecommendationRequest>
{
    public CaptureAiRecommendationRequestValidator()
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

        RuleFor(request => request.SubjectType)
            .NotEmpty()
            .WithMessage("Subject type is required.")
            .MaximumLength(
                AssistanceRequestAiRecommendation
                    .MaxSubjectTypeLength);

        RuleFor(request =>
                request.RecommendationKind)
            .NotEmpty()
            .WithMessage(
                "Recommendation kind is required.")
            .MaximumLength(
                AssistanceRequestAiRecommendation
                    .MaxKindLength);

        RuleFor(request => request.ProviderName)
            .NotEmpty()
            .WithMessage("Provider name is required.")
            .MaximumLength(
                AssistanceRequestAiRecommendation
                    .MaxProviderNameLength);

        RuleFor(request => request.ProviderVersion)
            .NotEmpty()
            .WithMessage("Provider version is required.")
            .MaximumLength(
                AssistanceRequestAiRecommendation
                    .MaxProviderVersionLength);

        RuleFor(request => request.Confidence)
            .InclusiveBetween(0m, 1m)
            .WithMessage(
                "Confidence must be between 0 and 1.");

        RuleFor(request => request.Score)
            .InclusiveBetween(0m, 1m)
            .When(request => request.Score.HasValue)
            .WithMessage(
                "Score must be between 0 and 1.");

        RuleFor(request => request.Explanation)
            .NotEmpty()
            .WithMessage(
                "Recommendation explanation is required.")
            .MaximumLength(
                AssistanceRequestAiRecommendation
                    .MaxExplanationLength);

        RuleFor(request => request.GeneratedAtUtc)
            .Must(timestamp =>
                timestamp.Kind == DateTimeKind.Utc)
            .WithMessage(
                "Generated timestamp must use UTC.");

        RuleFor(request => request.SourceMessageId)
            .NotEmpty()
            .WithMessage("Source message ID is required.");

        RuleFor(request => request.CorrelationId)
            .NotEmpty()
            .WithMessage("Correlation ID is required.");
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