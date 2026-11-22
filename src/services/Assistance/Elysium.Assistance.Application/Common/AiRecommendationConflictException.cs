namespace Elysium.Assistance.Application.Common;

public sealed class AiRecommendationConflictException
    : Exception
{
    public AiRecommendationConflictException(
        string message,
        Exception? innerException = null)
        : base(message, innerException)
    {
    }
}