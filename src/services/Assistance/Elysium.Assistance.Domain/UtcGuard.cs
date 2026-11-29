namespace Elysium.Assistance.Domain;

internal static class UtcGuard
{
    public static void EnsureUtc(
        DateTime value,
        string parameterName = "value")
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "The timestamp must use UTC.",
                parameterName);
        }
    }
}
