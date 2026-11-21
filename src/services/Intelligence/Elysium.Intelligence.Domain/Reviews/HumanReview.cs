namespace Elysium.Intelligence.Domain.Reviews;

public sealed class HumanReview
{
    private HumanReview()
    {
    }

    public HumanReview(
        Guid recommendationId,
        Guid reviewerUserId,
        ReviewDecision decision,
        bool reviewerIsAuthorised,
        string? overrideReason = null)
    {
        if (recommendationId == Guid.Empty)
        {
            throw new ArgumentException("Recommendation ID is required.", nameof(recommendationId));
        }

        if (reviewerUserId == Guid.Empty)
        {
            throw new ArgumentException("Reviewer user ID is required.", nameof(reviewerUserId));
        }

        if (!Enum.IsDefined(decision))
        {
            throw new ArgumentOutOfRangeException(nameof(decision), "Review decision is not supported.");
        }

        Id = Guid.NewGuid();
        RecommendationId = recommendationId;
        ReviewerUserId = reviewerUserId;
        Decision = decision;
        ReviewerIsAuthorised = reviewerIsAuthorised;
        OverrideReason = string.IsNullOrWhiteSpace(overrideReason) ? null : overrideReason.Trim();
        ReviewedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid RecommendationId { get; private set; }

    public Guid ReviewerUserId { get; private set; }

    public ReviewDecision Decision { get; private set; }

    public bool ReviewerIsAuthorised { get; private set; }

    public string? OverrideReason { get; private set; }

    public DateTime ReviewedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];
}
