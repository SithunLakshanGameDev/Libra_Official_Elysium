using Elysium.Assistance.Application.AssistanceRequests.Models;
using Elysium.Assistance.Contracts.AssistanceRequests.AiReviews;

namespace Elysium.Assistance.Application.AssistanceRequests.AiReviews;

public interface IAssistanceRequestAiReviewService
{
    Task<AiRecommendationCaptureResult> CaptureAsync(
        Guid requestId,
        CaptureAiRecommendationRequest request,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<AssistanceRequestAiReviewOperationResult>
        SubmitReviewAsync(
            Guid requestId,
            SubmitAiReviewRequest request,
            Guid reviewerUserId,
            AssistanceRequestAccessContext accessContext,
            CancellationToken cancellationToken);

    Task<AiReviewListResult> ListReviewsAsync(
        Guid requestId,
        AssistanceRequestAccessContext accessContext,
        CancellationToken cancellationToken);
}