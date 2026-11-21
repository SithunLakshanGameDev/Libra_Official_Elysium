using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Application.AssistanceRequests.AiReviews;

public sealed record AiReviewListResult(
    IReadOnlyCollection<AiReviewResponse>? Items,
    bool IsNotFound)
{
    public bool IsSuccess =>
        !IsNotFound && Items is not null;

    public static AiReviewListResult Success(
        IReadOnlyCollection<AiReviewResponse> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return new AiReviewListResult(
            items,
            IsNotFound: false);
    }

    public static AiReviewListResult NotFound()
    {
        return new AiReviewListResult(
            null,
            IsNotFound: true);
    }
}