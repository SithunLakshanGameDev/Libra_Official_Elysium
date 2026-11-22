namespace Elysium.Assistance.Domain.AssistanceRequests.AiReviews;

public sealed class AssistanceRequestAiRecommendation
{
    public const int MaxSubjectTypeLength = 100;
    public const int MaxKindLength = 100;
    public const int MaxProviderNameLength = 64;
    public const int MaxProviderVersionLength = 32;
    public const int MaxExplanationLength = 2000;
    public const int MaxCorrelationIdLength = 100;
    public Guid SourceMessageId { get; private set; }

    public Guid CorrelationId { get; private set; }

    private AssistanceRequestAiRecommendation()
    {
    }

    public AssistanceRequestAiRecommendation(
        Guid assistanceRequestId,
        Guid intelligenceRecommendationId,
        byte[] intelligenceRowVersion,
        string subjectType,
        string recommendationKind,
        string providerName,
        string providerVersion,
        decimal confidence,
        int? recommendedPriority,
        decimal? score,
        string explanation,
        DateTime generatedAtUtc,
        DateTime receivedAtUtc,
        Guid sourceMessageId,
        Guid correlationId)
    {
        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (intelligenceRecommendationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Intelligence recommendation ID is required.",
                nameof(intelligenceRecommendationId));
        }

        if (sourceMessageId == Guid.Empty)
        {
            throw new ArgumentException(
                "Source message ID is required.",
                nameof(sourceMessageId));
        }

        if (correlationId == Guid.Empty)
        {
            throw new ArgumentException(
                "Correlation ID is required.",
                nameof(correlationId));
        }

        ArgumentNullException.ThrowIfNull(
            intelligenceRowVersion);

        if (intelligenceRowVersion.Length == 0)
        {
            throw new ArgumentException(
                "Intelligence row version is required.",
                nameof(intelligenceRowVersion));
        }

        SubjectType = NormalizeRequired(
            subjectType,
            MaxSubjectTypeLength,
            nameof(subjectType));

        RecommendationKind = NormalizeRequired(
            recommendationKind,
            MaxKindLength,
            nameof(recommendationKind));

        ProviderName = NormalizeRequired(
            providerName,
            MaxProviderNameLength,
            nameof(providerName));

        ProviderVersion = NormalizeRequired(
            providerVersion,
            MaxProviderVersionLength,
            nameof(providerVersion));

        if (confidence is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(confidence),
                "Confidence must be between 0 and 1.");
        }

        if (score is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score),
                "Score must be between 0 and 1.");
        }

        Explanation = NormalizeRequired(
            explanation,
            MaxExplanationLength,
            nameof(explanation));

        EnsureUtc(generatedAtUtc, nameof(generatedAtUtc));
        EnsureUtc(receivedAtUtc, nameof(receivedAtUtc));

        if (receivedAtUtc < generatedAtUtc)
        {
            throw new ArgumentException(
                "Received time cannot be earlier than generated time.",
                nameof(receivedAtUtc));
        }

        Id = Guid.NewGuid();
        AssistanceRequestId = assistanceRequestId;
        IntelligenceRecommendationId =
            intelligenceRecommendationId;

        IntelligenceRowVersion =
            intelligenceRowVersion.ToArray();

        Confidence = confidence;
        RecommendedPriority = recommendedPriority;
        Score = score;
        GeneratedAtUtc = generatedAtUtc;
        ReceivedAtUtc = receivedAtUtc;
        SourceMessageId = sourceMessageId;
        CorrelationId = correlationId;
    }

    public Guid Id { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public Guid IntelligenceRecommendationId
    {
        get;
        private set;
    }

    public byte[] IntelligenceRowVersion
    {
        get;
        private set;
    } = [];

    public string SubjectType
    {
        get;
        private set;
    } = string.Empty;

    public string RecommendationKind
    {
        get;
        private set;
    } = string.Empty;

    public string ProviderName
    {
        get;
        private set;
    } = string.Empty;

    public string ProviderVersion
    {
        get;
        private set;
    } = string.Empty;

    public decimal Confidence { get; private set; }

    public int? RecommendedPriority { get; private set; }

    public decimal? Score { get; private set; }

    public string Explanation
    {
        get;
        private set;
    } = string.Empty;

    public DateTime GeneratedAtUtc { get; private set; }

    public DateTime ReceivedAtUtc { get; private set; }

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

    private static void EnsureUtc(
        DateTime value,
        string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "The timestamp must use UTC.",
                parameterName);
        }
    }
}