namespace Elysium.Resources.Application.Exceptions;

public sealed class ResourceServiceException : Exception
{
    public ResourceServiceException(string message, int statusCode, string problemType)
        : base(message)
    {
        StatusCode = statusCode;
        ProblemType = problemType;
    }

    public int StatusCode { get; }

    public string ProblemType { get; }
}