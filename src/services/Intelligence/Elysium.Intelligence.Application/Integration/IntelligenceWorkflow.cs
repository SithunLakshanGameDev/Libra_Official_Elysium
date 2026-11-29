namespace Elysium.Intelligence.Application.Integration;

public static class IntelligenceWorkflow
{
    public static readonly Guid ActorId = Guid.Parse("8f0b1c2d-3e4f-4a6b-8c8d-9e0f1a2b3c4d");

    public const string ConsumerName = "Intelligence.Integration.v1";

    public const string ProducerName = "IntelligenceService";

    public const string AssistanceSubjectType = "AssistanceRequest";

    public const string VolunteerSubjectType = "VolunteerAssignment";

    public const int SupportedEventVersion = 1;
}

public sealed class WorkflowNotificationOptions
{
    public const string DefaultRecipient = "coordinator@elysium.local";

    public WorkflowNotificationOptions(string? recipient)
    {
        Recipient = string.IsNullOrWhiteSpace(recipient) || !recipient.Contains('@', StringComparison.Ordinal)
            ? DefaultRecipient
            : recipient.Trim();
    }

    public string Recipient { get; }
}

public interface IIntegrationEventPublisher
{
    Task PublishAsync(
        Guid messageId,
        string eventType,
        int eventVersion,
        string payloadJson,
        string correlationId,
        string producer,
        DateTime occurredAtUtc,
        CancellationToken cancellationToken);
}
