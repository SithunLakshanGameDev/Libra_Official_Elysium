namespace Elysium.Assistance.Domain.AssistanceRequests.AiReviews;

public static class AssistanceRequestAiReviewPolicy
{
    public static AssistanceRequestAiReviewResult Evaluate(
        AiReviewDecision decision,
        AiReviewDecision? latestDecision)
    {
        if (!Enum.IsDefined(decision))
        {
            return AssistanceRequestAiReviewResult.Rejected(
                "The AI review decision is invalid.");
        }

        if (latestDecision.HasValue
            && !Enum.IsDefined(latestDecision.Value))
        {
            return AssistanceRequestAiReviewResult.Rejected(
                "The latest AI review decision is invalid.");
        }

        if (latestDecision is
            AiReviewDecision.Approved
            or AiReviewDecision.Modified
            or AiReviewDecision.Rejected)
        {
            return AssistanceRequestAiReviewResult.Rejected(
                "A final AI review decision has already been recorded.");
        }

        if (latestDecision == AiReviewDecision.Deferred
            && decision == AiReviewDecision.Deferred)
        {
            return AssistanceRequestAiReviewResult.Rejected(
                "A deferred AI review must be followed by " +
                "a final decision.");
        }

        return decision switch
        {
            AiReviewDecision.Approved =>
                AssistanceRequestAiReviewResult.Allowed(
                    overrideReasonRequired: false,
                    reviewExplanationRequired: false,
                    isFinalDecision: true),

            AiReviewDecision.Modified =>
                AssistanceRequestAiReviewResult.Allowed(
                    overrideReasonRequired: true,
                    reviewExplanationRequired: false,
                    isFinalDecision: true),

            AiReviewDecision.Rejected =>
                AssistanceRequestAiReviewResult.Allowed(
                    overrideReasonRequired: true,
                    reviewExplanationRequired: false,
                    isFinalDecision: true),

            AiReviewDecision.Deferred =>
                AssistanceRequestAiReviewResult.Allowed(
                    overrideReasonRequired: false,
                    reviewExplanationRequired: true,
                    isFinalDecision: false),

            _ => AssistanceRequestAiReviewResult.Rejected(
                "The AI review decision is invalid.")
        };
    }
}