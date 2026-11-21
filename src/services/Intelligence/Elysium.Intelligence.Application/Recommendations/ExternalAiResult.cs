using Elysium.Intelligence.Domain.Recommendations;

namespace Elysium.Intelligence.Application.Recommendations;

public sealed record ExternalAiResult(
    bool Succeeded,
    Recommendation? Recommendation,
    string? FailureReason)
{
    public static ExternalAiResult Failed(string reason)
    {
        return new ExternalAiResult(false, null, reason);
    }

    public static ExternalAiResult Success(Recommendation recommendation)
    {
        ArgumentNullException.ThrowIfNull(recommendation);
        return new ExternalAiResult(true, recommendation, null);
    }
}
