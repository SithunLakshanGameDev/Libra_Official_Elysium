namespace Elysium.Assistance.Contracts.IntegrationEvents;

public sealed record AlertPublished(
    Guid AlertId,
    string? Severity,
    string? Title,
    string? Body,
    string? TargetRole,
    string? Link);