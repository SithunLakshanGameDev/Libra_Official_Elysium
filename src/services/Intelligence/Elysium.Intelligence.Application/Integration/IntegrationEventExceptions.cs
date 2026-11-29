namespace Elysium.Intelligence.Application.Integration;

public sealed class PermanentIntegrationException : Exception
{
    public PermanentIntegrationException(string message)
        : base(message)
    {
    }

    public PermanentIntegrationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public sealed class RecommendationNotReadyException : Exception
{
    public RecommendationNotReadyException(Guid recommendationId)
        : base("The recommendation is not stored yet.")
    {
        RecommendationId = recommendationId;
    }

    public Guid RecommendationId { get; }
}
