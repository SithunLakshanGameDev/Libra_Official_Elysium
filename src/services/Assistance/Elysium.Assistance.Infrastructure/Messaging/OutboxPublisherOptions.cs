namespace Elysium.Assistance.Infrastructure.Messaging;

public sealed class OutboxPublisherOptions
{
    public const string SectionName =
        "OutboxPublisher";

    public int BatchSize { get; set; } = 50;

    public int PollSeconds { get; set; } = 5;
}