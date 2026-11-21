using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Application.AssistanceRequests.AiReviews;

public enum AiRecommendationCaptureFailure
{
    None = 0,
    NotFound = 1,
    Conflict = 2
}

public sealed record AiRecommendationCaptureResult(
    AiRecommendationResponse? Response,
    AiRecommendationCaptureFailure Failure,
    string? Error)
{
    public bool IsSuccess =>
        Failure == AiRecommendationCaptureFailure.None
        && Response is not null;

    public static AiRecommendationCaptureResult Success(
        AiRecommendationResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new AiRecommendationCaptureResult(
            response,
            AiRecommendationCaptureFailure.None,
            null);
    }

    public static AiRecommendationCaptureResult Failed(
        AiRecommendationCaptureFailure failure,
        string? error = null)
    {
        if (failure == AiRecommendationCaptureFailure.None)
        {
            throw new ArgumentException(
                "A failed result requires a failure type.",
                nameof(failure));
        }

        return new AiRecommendationCaptureResult(
            null,
            failure,
            error);
    }
}