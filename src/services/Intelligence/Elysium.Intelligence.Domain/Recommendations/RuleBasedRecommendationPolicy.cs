using System.Globalization;

namespace Elysium.Intelligence.Domain.Recommendations;

public static class RuleBasedRecommendationPolicy
{
    public const string ProviderName = "rule-based";

    public const string ProviderVersion = "1";

    public static Recommendation Create(
        Guid subjectId,
        string subjectType,
        RecommendationKind kind,
        int urgency,
        int peopleAffected,
        decimal coverageRatio)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.");
        }

        if (urgency is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(urgency),
                "Urgency must be between 0 and 100.");
        }

        if (peopleAffected < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(peopleAffected),
                "People affected cannot be negative.");
        }

        if (coverageRatio < 0m || coverageRatio > 1m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(coverageRatio),
                "Coverage ratio must be between 0 and 1.");
        }

        var normalizedSubjectType = subjectType?.Trim() ?? string.Empty;
        var confidence = kind switch
        {
            RecommendationKind.Priority => PriorityConfidence(urgency, peopleAffected),
            RecommendationKind.Allocation => AllocationConfidence(coverageRatio),
            RecommendationKind.Informational => 0.5000m,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.")
        };

        var explanation = kind switch
        {
            RecommendationKind.Priority =>
                $"Priority recommendation based on urgency {urgency.ToString(CultureInfo.InvariantCulture)} and {peopleAffected.ToString(CultureInfo.InvariantCulture)} people affected. Confidence {FormatConfidence(confidence)}.",
            RecommendationKind.Allocation =>
                $"Allocation recommendation based on coverage ratio {coverageRatio.ToString("0.####", CultureInfo.InvariantCulture)}. Confidence {FormatConfidence(confidence)}.",
            RecommendationKind.Informational =>
                $"Informational recommendation recorded for {normalizedSubjectType}. Confidence {FormatConfidence(confidence)}.",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.")
        };

        return new Recommendation(
            subjectId,
            normalizedSubjectType,
            kind,
            ProviderName,
            ProviderVersion,
            confidence,
            explanation);
    }

    private static decimal PriorityConfidence(int urgency, int peopleAffected)
    {
        var cappedPeople = Math.Min(peopleAffected, 500);
        var confidence = 0.40m
            + (urgency / 100m * 0.45m)
            + (cappedPeople / 500m * 0.15m);

        return decimal.Round(confidence, 4, MidpointRounding.AwayFromZero);
    }

    private static decimal AllocationConfidence(decimal coverageRatio)
    {
        var confidence = 0.20m + (coverageRatio * 0.70m);
        return decimal.Round(confidence, 4, MidpointRounding.AwayFromZero);
    }

    private static string FormatConfidence(decimal confidence)
    {
        return confidence.ToString("0.0000", CultureInfo.InvariantCulture);
    }
}
