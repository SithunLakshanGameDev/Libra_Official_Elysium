namespace Elysium.Assistance.Domain.AssistanceRequests.AiReviews;

public sealed record AssistanceRequestAiReviewResult(
    bool IsAllowed,
    bool OverrideReasonRequired,
    bool ReviewExplanationRequired,
    bool IsFinalDecision,
    string? Error)
{
    public static AssistanceRequestAiReviewResult Allowed(
        bool overrideReasonRequired,
        bool reviewExplanationRequired,
        bool isFinalDecision)
    {
        return new AssistanceRequestAiReviewResult(
            IsAllowed: true,
            OverrideReasonRequired:
                overrideReasonRequired,
            ReviewExplanationRequired:
                reviewExplanationRequired,
            IsFinalDecision:
                isFinalDecision,
            Error: null);
    }

    public static AssistanceRequestAiReviewResult Rejected(
        string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            throw new ArgumentException(
                "An error message is required.",
                nameof(error));
        }

        return new AssistanceRequestAiReviewResult(
            IsAllowed: false,
            OverrideReasonRequired: false,
            ReviewExplanationRequired: false,
            IsFinalDecision: false,
            Error: error);
    }
}