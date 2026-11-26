namespace Elysium.Assistance.Domain.AssistanceRequests.AiReviews;

public sealed class AssistanceRequestAiReview
{
    public const int MaxOverrideReasonLength = 2000;
    public const int MaxReviewNotesLength = 2000;
    public const int MaxCorrelationIdLength = 100;

    private AssistanceRequestAiReview()
    {
    }

    public AssistanceRequestAiReview(
        Guid assistanceRequestId,
        Guid aiRecommendationSnapshotId,
        Guid intelligenceRecommendationId,
        int reviewSequence,
        AiReviewDecision decision,
        Guid reviewerUserId,
        DateTime reviewedAtUtc,
        string correlationId,
        string? overrideReason = null,
        string? reviewNotes = null,
        int? modifiedPriority = null,
        Guid? modifiedCoordinatorUserId = null)
    {
        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (aiRecommendationSnapshotId == Guid.Empty)
        {
            throw new ArgumentException(
                "AI recommendation snapshot ID is required.",
                nameof(aiRecommendationSnapshotId));
        }

        if (intelligenceRecommendationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Intelligence recommendation ID is required.",
                nameof(intelligenceRecommendationId));
        }

        if (reviewSequence < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(reviewSequence),
                "Review sequence must be at least 1.");
        }

        if (!Enum.IsDefined(decision))
        {
            throw new ArgumentOutOfRangeException(
                nameof(decision),
                "AI review decision is invalid.");
        }

        if (reviewerUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Reviewer user ID is required.",
                nameof(reviewerUserId));
        }

        if (reviewedAtUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "Reviewed timestamp must use UTC.",
                nameof(reviewedAtUtc));
        }

        var normalizedOverrideReason =
            NormalizeOptional(
                overrideReason,
                MaxOverrideReasonLength,
                nameof(overrideReason));

        var normalizedReviewNotes =
            NormalizeOptional(
                reviewNotes,
                MaxReviewNotesLength,
                nameof(reviewNotes));

        if (decision is
                AiReviewDecision.Modified
                or AiReviewDecision.Rejected
            && string.IsNullOrWhiteSpace(
                normalizedOverrideReason))
        {
            throw new ArgumentException(
                "An override reason is required for " +
                "a modified or rejected AI recommendation.",
                nameof(overrideReason));
        }

        if (decision == AiReviewDecision.Deferred
            && string.IsNullOrWhiteSpace(
                normalizedReviewNotes))
        {
            throw new ArgumentException(
                "Review notes are required when " +
                "an AI review is deferred.",
                nameof(reviewNotes));
        }

        if (decision == AiReviewDecision.Modified
            && !modifiedPriority.HasValue
            && !modifiedCoordinatorUserId.HasValue)
        {
            throw new ArgumentException(
                "A modified decision must change at least " +
                "one recommendation field.");
        }

        if (decision != AiReviewDecision.Modified
            && (modifiedPriority.HasValue
                || modifiedCoordinatorUserId.HasValue))
        {
            throw new ArgumentException(
                "Modified recommendation values are allowed " +
                "only for a Modified decision.");
        }

        if (modifiedCoordinatorUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Modified coordinator user ID cannot be empty.",
                nameof(modifiedCoordinatorUserId));
        }

        Id = Guid.NewGuid();
        AssistanceRequestId = assistanceRequestId;
        AiRecommendationSnapshotId =
            aiRecommendationSnapshotId;
        IntelligenceRecommendationId =
            intelligenceRecommendationId;
        ReviewSequence = reviewSequence;
        Decision = decision;
        OverrideReason = normalizedOverrideReason;
        ReviewNotes = normalizedReviewNotes;
        ModifiedPriority = modifiedPriority;
        ModifiedCoordinatorUserId =
            modifiedCoordinatorUserId;
        ReviewerUserId = reviewerUserId;
        ReviewedAtUtc = reviewedAtUtc;
        CorrelationId = NormalizeRequired(
            correlationId,
            MaxCorrelationIdLength,
            nameof(correlationId));
    }

    public Guid Id { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public Guid AiRecommendationSnapshotId
    {
        get;
        private set;
    }

    public Guid IntelligenceRecommendationId
    {
        get;
        private set;
    }

    public int ReviewSequence { get; private set; }

    public AiReviewDecision Decision { get; private set; }

    public string? OverrideReason { get; private set; }

    public string? ReviewNotes { get; private set; }

    public int? ModifiedPriority { get; private set; }

    public Guid? ModifiedCoordinatorUserId
    {
        get;
        private set;
    }

    public Guid ReviewerUserId { get; private set; }

    public DateTime ReviewedAtUtc { get; private set; }

    public string CorrelationId
    {
        get;
        private set;
    } = string.Empty;

    public bool IsFinalDecision =>
        Decision != AiReviewDecision.Deferred;

    public bool WasOverridden =>
        Decision is
            AiReviewDecision.Modified
            or AiReviewDecision.Rejected;

    public byte[] RowVersion
    {
        get;
        private set;
    } = [];

    private static string NormalizeRequired(
        string value,
        int maximumLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "A value is required.",
                parameterName);
        }

        var normalized = value.Trim();

        if (normalized.Length > maximumLength)
        {
            throw new ArgumentException(
                $"The value must not exceed " +
                $"{maximumLength} characters.",
                parameterName);
        }

        return normalized;
    }

    private static string? NormalizeOptional(
        string? value,
        int maximumLength,
        string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = value.Trim();

        if (normalized.Length > maximumLength)
        {
            throw new ArgumentException(
                $"The value must not exceed " +
                $"{maximumLength} characters.",
                parameterName);
        }

        return normalized;
    }
}