namespace Elysium.Assistance.Application.AssistanceRequests;

public static class AssistanceRequestReferenceGenerator
{
    public static string Generate()
    {
        var timestamp = DateTime.UtcNow
            .ToString("yyyyMMddHHmmss");

        var suffix = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        return $"AST-{timestamp}-{suffix}";
    }
}