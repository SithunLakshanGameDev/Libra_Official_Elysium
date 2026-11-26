using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Application.AssistanceRequests.AiReviews;

public enum AssistanceRequestAiReviewFailure
{
    None = 0,
    NotFound = 1,
    InvalidOperation = 2,
    Conflict = 3,
    ConcurrencyConflict = 4
}

public sealed record AssistanceRequestAiReviewOperationResult(
    AiReviewResponse? Response,
    AssistanceRequestAiReviewFailure Failure,
    string? Error)
{
    public bool IsSuccess =>
        Failure == AssistanceRequestAiReviewFailure.None
        && Response is not null;

    public static AssistanceRequestAiReviewOperationResult
        Success(AiReviewResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new AssistanceRequestAiReviewOperationResult(
            response,
            AssistanceRequestAiReviewFailure.None,
            null);
    }

    public static AssistanceRequestAiReviewOperationResult
        Failed(
            AssistanceRequestAiReviewFailure failure,
            string? error = null)
    {
        if (failure ==
            AssistanceRequestAiReviewFailure.None)
        {
            throw new ArgumentException(
                "A failed result requires a failure type.",
                nameof(failure));
        }

        return new AssistanceRequestAiReviewOperationResult(
            null,
            failure,
            error);
    }
}