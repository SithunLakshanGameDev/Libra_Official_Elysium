using System.Globalization;
using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Recommendations;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed class AdvisoryRecommendationService
{
    private readonly IAiRecommendationProvider _recommendationProvider;
    private readonly IRecommendationRepository _recommendations;

    public AdvisoryRecommendationService(
        IAiRecommendationProvider recommendationProvider,
        IRecommendationRepository recommendations)
    {
        _recommendationProvider = recommendationProvider;
        _recommendations = recommendations;
    }

    public Task<AdvisoryRecommendation> CreateAsync(
        RecommendationRequest request,
        Guid actorId,
        CancellationToken cancellationToken)
    {
        return CreateAsync(request, actorId, correlationId: null, cancellationToken);
    }

    public async Task<AdvisoryRecommendation> CreateAsync(
        RecommendationRequest request,
        Guid actorId,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (actorId == Guid.Empty)
        {
            throw new ArgumentException("Actor ID is required.", nameof(actorId));
        }

        var recommendation = await _recommendationProvider.RecommendAsync(request, cancellationToken);
        var audit = new AuditRecord(
            actorId,
            "recommendation.recorded",
            recommendation.SubjectType,
            recommendation.SubjectId,
            BuildPayloadSummary(recommendation),
            correlationId);

        await _recommendations.AddAsync(recommendation, audit, cancellationToken);
        return new AdvisoryRecommendation(recommendation, audit);
    }

    public Task<Recommendation?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Recommendation ID is required.", nameof(id));
        }

        return _recommendations.GetAsync(id, cancellationToken);
    }

    public async Task<HumanDecisionRecord> ReviewAsync(
        Guid recommendationId,
        Guid reviewerUserId,
        ReviewDecision decision,
        bool reviewerIsAuthorised,
        string? overrideReason,
        string? correlationId,
        CancellationToken cancellationToken)
    {
        if (recommendationId == Guid.Empty)
        {
            throw new ArgumentException("Recommendation ID is required.", nameof(recommendationId));
        }

        if (!reviewerIsAuthorised)
        {
            throw new UnauthorizedAccessException("Authorised human review is required.");
        }

        if (decision is not (ReviewDecision.Approved or ReviewDecision.Rejected))
        {
            throw new ArgumentException(
                "The review endpoint accepts Approved or Rejected.",
                nameof(decision));
        }

        if (decision == ReviewDecision.Rejected && string.IsNullOrWhiteSpace(overrideReason))
        {
            throw new ArgumentException(
                "Override reason is required when a recommendation is rejected.",
                nameof(overrideReason));
        }

        var recommendation = await _recommendations.GetAsync(recommendationId, cancellationToken);
        if (recommendation is null)
        {
            throw new KeyNotFoundException("Recommendation was not found.");
        }

        var originalStatus = recommendation.Status;
        var review = new HumanReview(
            recommendation.Id,
            reviewerUserId,
            decision,
            reviewerIsAuthorised,
            overrideReason);
        recommendation.ApplyReview(review);

        var audit = new AuditRecord(
            reviewerUserId,
            "recommendation.reviewed",
            recommendation.SubjectType,
            recommendation.SubjectId,
            BuildReviewSummary(recommendation, originalStatus, review),
            correlationId);

        await _recommendations.SaveReviewAsync(recommendation, review, audit, cancellationToken);
        return new HumanDecisionRecord(recommendation, review, audit, originalStatus);
    }

    public Task<IReadOnlyList<AuditRecord>> ListAuditsAsync(
        string subjectType,
        Guid? subjectId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(subjectType))
        {
            throw new ArgumentException("Subject type is required.", nameof(subjectType));
        }

        if (skip < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skip), "Skip cannot be negative.");
        }

        if (take is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(take), "Take must be between 1 and 100.");
        }

        return _recommendations.ListAuditsAsync(subjectType.Trim(), subjectId, skip, take, cancellationToken);
    }

    private static string BuildReviewSummary(
        Recommendation recommendation,
        RecommendationStatus originalStatus,
        HumanReview review)
    {
        var reason = string.IsNullOrWhiteSpace(review.OverrideReason) ? "none" : review.OverrideReason;
        return string.Format(
            CultureInfo.InvariantCulture,
            "recommendationId={0};originalStatus={1};finalStatus={2};decision={3};reviewer={4};overrideReason={5}",
            recommendation.Id,
            originalStatus,
            recommendation.Status,
            review.Decision,
            review.ReviewerUserId,
            reason);
    }

    private static string BuildPayloadSummary(Recommendation recommendation)
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "recommendationId={0};provider={1};version={2};priority={3};score={4};confidence={5:0.0000};status={6};requiresReview={7}",
            recommendation.Id,
            recommendation.ProviderName,
            recommendation.ProviderVersion,
            recommendation.Priority?.ToString() ?? "none",
            recommendation.Score?.ToString("0.0000", CultureInfo.InvariantCulture) ?? "none",
            recommendation.Confidence,
            recommendation.Status,
            recommendation.RequiresHumanReview);
    }
}
