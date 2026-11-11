using System.Globalization;

namespace Elysium.Intelligence.Domain.Recommendations;

public static class RuleBasedRecommendationPolicy
{
    public const string ProviderName = "rule-based";

    public const string ProviderVersion = "2";

    public const decimal UrgencyWeight = 0.70m;

    public const decimal PeopleAffectedWeight = 0.30m;

    public const int PeopleAffectedCap = 500;

    public const decimal CompleteInputConfidence = 0.9000m;

    public const decimal PartialInputConfidence = 0.5500m;

    public const decimal MissingInputConfidence = 0.2500m;

    // Priority score = (urgency / 100) * UrgencyWeight
    //   + (min(peopleAffected, PeopleAffectedCap) / PeopleAffectedCap) * PeopleAffectedWeight.
    // A missing factor is dropped and the remaining weight is renormalized.
    // Confidence is CompleteInputConfidence when both factors are present,
    // PartialInputConfidence when one is omitted, and MissingInputConfidence when both are omitted.
    // Bands: Critical >= 0.80, High >= 0.55, Medium >= 0.30, otherwise Low.

    public static Recommendation Create(
        Guid subjectId,
        string subjectType,
        RecommendationKind kind,
        int? urgency,
        int? peopleAffected,
        decimal? coverageRatio)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.");
        }

        if (urgency is int urgencyValue && urgencyValue is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(urgency),
                "Urgency must be between 0 and 100.");
        }

        if (peopleAffected is int peopleValue && peopleValue < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(peopleAffected),
                "People affected cannot be negative.");
        }

        if (coverageRatio is decimal coverageValue && coverageValue is < 0m or > 1m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(coverageRatio),
                "Coverage ratio must be between 0 and 1.");
        }

        var normalizedSubjectType = subjectType?.Trim() ?? string.Empty;
        if (kind == RecommendationKind.Priority)
        {
            var priority = BuildPriority(urgency, peopleAffected);
            return new Recommendation(
                subjectId,
                normalizedSubjectType,
                kind,
                ProviderName,
                ProviderVersion,
                priority.Confidence,
                priority.Explanation,
                priority.Level,
                priority.Score);
        }

        if (kind == RecommendationKind.Allocation && coverageRatio is null)
        {
            throw new ArgumentException("Coverage ratio is required.", nameof(coverageRatio));
        }

        var confidence = kind switch
        {
            RecommendationKind.Allocation => AllocationConfidence(coverageRatio!.Value),
            RecommendationKind.Informational => 0.5000m,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), "Recommendation kind is not supported.")
        };

        var explanation = kind switch
        {
            RecommendationKind.Allocation =>
                $"Allocation recommendation based on coverage ratio {coverageRatio!.Value.ToString("0.####", CultureInfo.InvariantCulture)}. Confidence {FormatDecimal(confidence)}.",
            RecommendationKind.Informational =>
                $"Informational recommendation recorded for {normalizedSubjectType}. Confidence {FormatDecimal(confidence)}.",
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

    private static PriorityAdvice BuildPriority(int? urgency, int? peopleAffected)
    {
        decimal weighted = 0m;
        decimal weight = 0m;

        if (urgency is int urgencyValue)
        {
            weighted += urgencyValue / 100m * UrgencyWeight;
            weight += UrgencyWeight;
        }

        if (peopleAffected is int peopleValue)
        {
            var cappedPeople = Math.Min(peopleValue, PeopleAffectedCap);
            weighted += cappedPeople / (decimal)PeopleAffectedCap * PeopleAffectedWeight;
            weight += PeopleAffectedWeight;
        }

        var score = weight == 0m
            ? 0m
            : decimal.Round(weighted / weight, 4, MidpointRounding.AwayFromZero);
        var level = ToPriority(score);
        var confidence = (urgency.HasValue, peopleAffected.HasValue) switch
        {
            (true, true) => CompleteInputConfidence,
            (false, false) => MissingInputConfidence,
            _ => PartialInputConfidence
        };

        return new PriorityAdvice(
            level,
            score,
            confidence,
            BuildPriorityExplanation(level, urgency, peopleAffected, score, confidence));
    }

    private static PriorityLevel ToPriority(decimal score)
    {
        if (score >= 0.80m)
        {
            return PriorityLevel.Critical;
        }

        if (score >= 0.55m)
        {
            return PriorityLevel.High;
        }

        if (score >= 0.30m)
        {
            return PriorityLevel.Medium;
        }

        return PriorityLevel.Low;
    }

    private static string BuildPriorityExplanation(
        PriorityLevel level,
        int? urgency,
        int? peopleAffected,
        decimal score,
        decimal confidence)
    {
        var factors = new List<string>();
        var omitted = new List<string>();

        if (urgency is int urgencyValue)
        {
            factors.Add(
                $"urgency {urgencyValue.ToString(CultureInfo.InvariantCulture)} (weight 0.70)");
        }
        else
        {
            omitted.Add("urgency");
        }

        if (peopleAffected is int peopleValue)
        {
            var capNote = peopleValue > PeopleAffectedCap ? ", cap 500" : string.Empty;
            factors.Add(
                $"people affected {peopleValue.ToString(CultureInfo.InvariantCulture)} (weight 0.30{capNote})");
        }
        else
        {
            omitted.Add("people affected");
        }

        var factorText = factors.Count == 0 ? "none" : string.Join(", ", factors);
        var omittedText = omitted.Count == 0
            ? string.Empty
            : $" Omitted factors: {string.Join(", ", omitted)}.";

        return $"Priority {level}. Material factors: {factorText}.{omittedText} Score {FormatDecimal(score)}. Confidence {FormatDecimal(confidence)}.";
    }

    private static decimal AllocationConfidence(decimal coverageRatio)
    {
        var confidence = 0.20m + (coverageRatio * 0.70m);
        return decimal.Round(confidence, 4, MidpointRounding.AwayFromZero);
    }

    private static string FormatDecimal(decimal value)
    {
        return value.ToString("0.0000", CultureInfo.InvariantCulture);
    }

    private readonly record struct PriorityAdvice(
        PriorityLevel Level,
        decimal Score,
        decimal Confidence,
        string Explanation);
}
