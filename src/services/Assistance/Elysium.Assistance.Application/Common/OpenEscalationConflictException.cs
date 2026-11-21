namespace Elysium.Assistance.Application.Common;

public sealed class OpenEscalationConflictException
    : Exception
{
    public OpenEscalationConflictException(
        string message,
        Exception? innerException = null)
        : base(message, innerException)
    {
    }
}