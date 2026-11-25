using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Domain.Recommendations;

public sealed class Recommendation
{
    public const int MaxSubjectTypeLength = 64;

    private Recommendation()
    {
    }

    public Recommendation(
        Guid subjectId,
        string subjectType,
        RecommendationKind kind,
        string providerName,
        string providerVersion,
        decimal confidence,
        string explanation,
        PriorityLevel? priority = null,
        decimal? score = null)
    {
        if (subjectId == Guid.Empty)
        {
            throw new ArgumentException("Subject ID is required.", nameof(subjectId));
        }

        if (string.IsNullOrWhiteSpace(subjectType))
        {
            throw new ArgumentException("Subject type is required.", nameof(subjectType));
        }

        var normalizedSubjectType = subjectType.Trim();
        if (normalizedSubjectType.Length > MaxSubjectTypeLength)
        {
            throw new ArgumentException(
                $"Subject type must be {MaxSubjectTypeLength} characters or fewer.",
                nameof(subjectType));
        }

        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.");
        }

        if (string.IsNullOrWhiteSpace(providerName))
        {
            throw new ArgumentException("Provider name is required.", nameof(providerName));
        }

        if (string.IsNullOrWhiteSpace(providerVersion))
        {
            throw new ArgumentException("Provider version is required.", nameof(providerVersion));
        }

        if (confidence < 0m || confidence > 1m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(confidence),
                "Confidence must be between 0 and 1.");
        }

        if (string.IsNullOrWhiteSpace(explanation))
        {
            throw new ArgumentException("Explanation is required.", nameof(explanation));
        }

        if (kind == RecommendationKind.Priority)
        {
            if (priority is null)
            {
                throw new ArgumentException(
                    "Priority is required for a priority recommendation.",
                    nameof(priority));
            }

            if (!Enum.IsDefined(priority.Value))
            {
                throw new ArgumentOutOfRangeException(nameof(priority), "Priority is not supported.");
            }

            if (score is not decimal scoreValue)
            {
                throw new ArgumentException(
                    "Score is required for a priority recommendation.",
                    nameof(score));
            }

            if (scoreValue < 0m || scoreValue > 1m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(score),
                    "Score must be between 0 and 1.");
            }
        }
        else if (priority is not null || score is not null)
        {
            throw new ArgumentException(
                "Priority and score apply only to priority recommendations.",
                nameof(priority));
        }

        Id = Guid.NewGuid();
        SubjectId = subjectId;
        SubjectType = normalizedSubjectType;
        Kind = kind;
        ProviderName = providerName.Trim();
        ProviderVersion = providerVersion.Trim();
        Confidence = decimal.Round(confidence, 4, MidpointRounding.AwayFromZero);
        Explanation = explanation.Trim();
        Priority = priority;
        Score = score is null
            ? null
            : decimal.Round(score.Value, 4, MidpointRounding.AwayFromZero);
        RequiresHumanReview = kind is RecommendationKind.Priority or RecommendationKind.Allocation;
        Status = RequiresHumanReview
            ? RecommendationStatus.AwaitingReview
            : RecommendationStatus.Recorded;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid SubjectId { get; private set; }

    public string SubjectType { get; private set; } = string.Empty;

    public RecommendationKind Kind { get; private set; }

    public string ProviderName { get; private set; } = string.Empty;

    public string ProviderVersion { get; private set; } = string.Empty;

    public decimal Confidence { get; private set; }

    public PriorityLevel? Priority { get; private set; }

    public decimal? Score { get; private set; }

    public string Explanation { get; private set; } = string.Empty;

    public bool RequiresHumanReview { get; private set; }

    public RecommendationStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void ApplyReview(HumanReview review)
    {
        ArgumentNullException.ThrowIfNull(review);

        if (review.RecommendationId != Id)
        {
            throw new ArgumentException(
                "Review does not belong to this recommendation.",
                nameof(review));
        }

        if (Status is RecommendationStatus.Accepted or RecommendationStatus.Rejected)
        {
            throw new InvalidOperationException("Recommendation has already been reviewed.");
        }

        if (!review.ReviewerIsAuthorised)
        {
            throw new InvalidOperationException("Authorised human review is required.");
        }

        if (review.Decision == ReviewDecision.Deferred)
        {
            return;
        }

        if (review.Decision is not (ReviewDecision.Approved or ReviewDecision.Modified or ReviewDecision.Rejected))
        {
            throw new ArgumentOutOfRangeException(nameof(review), "Review decision is not supported.");
        }

        Status = review.Decision == ReviewDecision.Rejected
            ? RecommendationStatus.Rejected
            : RecommendationStatus.Accepted;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
