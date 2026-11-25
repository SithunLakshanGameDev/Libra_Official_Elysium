using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Tests.Domain;

public sealed class OutboxMessageTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesMessage()
    {
        var occurredAtUtc = DateTime.UtcNow;
        var eventId = Guid.NewGuid();

        var message = CreateMessage(eventId,occurredAtUtc);

        Assert.NotEqual(Guid.Empty, message.Id);
        Assert.Equal(eventId, message.EventId);
        Assert.Equal("AIRecommendationReviewed",message.EventType);
        Assert.Equal(1, message.EventVersion);
        Assert.Equal("Assistance", message.Producer);
        Assert.False(message.IsPublished);
        Assert.Equal(0, message.AttemptCount);
        Assert.Null(message.PublishedAtUtc);
        Assert.Null(message.LastError);
    }

    [Fact]
    public void Constructor_WithEmptyEventId_Throws()
    {
        var action = () =>
            new OutboxMessage(
                Guid.Empty,
                "AIRecommendationReviewed",
                1,
                "{}",
                "corr-1",
                "Assistance",
                DateTime.UtcNow);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Constructor_WithNonUtcTimestamp_Throws()
    {
        var action = () =>
            new OutboxMessage(
                Guid.NewGuid(),
                "AIRecommendationReviewed",
                1,
                "{}",
                "corr-1",
                "Assistance",
                DateTime.Now);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void RecordAttempt_IncrementsCountAndStoresError()
    {
        var message = CreateMessage();

        message.RecordFailure("Broker was unavailable.");

        Assert.Equal(1, message.AttemptCount);
        Assert.Equal("Broker was unavailable.",message.LastError);
    }

    [Fact]
    public void MarkPublished_SetsPublishedTimestamp()
    {
        var occurredAtUtc = DateTime.UtcNow;
        var publishedAtUtc = occurredAtUtc.AddSeconds(5);

        var message = CreateMessage(occurredAtUtc: occurredAtUtc);

        message.RecordFailure("Temporary failure.");

        message.MarkPublished(publishedAtUtc);

        Assert.True(message.IsPublished);
        Assert.Equal(publishedAtUtc,message.PublishedAtUtc);
        Assert.Null(message.LastError);
    }

    [Fact]
    public void MarkPublished_Twice_Throws()
    {
        var occurredAtUtc = DateTime.UtcNow;
        var message = CreateMessage(occurredAtUtc: occurredAtUtc);
        message.MarkPublished(occurredAtUtc.AddSeconds(1));
        var action = () => message.MarkPublished(occurredAtUtc.AddSeconds(2));
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void MarkPublished_BeforeOccurrence_Throws()
    {
        var occurredAtUtc = DateTime.UtcNow;
        var message = CreateMessage(occurredAtUtc: occurredAtUtc);
        var action = () => message.MarkPublished(occurredAtUtc.AddSeconds(-1));
        Assert.Throws<ArgumentException>(action);
    }

    private static OutboxMessage CreateMessage(
        Guid? eventId = null,
        DateTime? occurredAtUtc = null)
    {
        return new OutboxMessage(
            eventId ?? Guid.NewGuid(),
            "AIRecommendationReviewed",
            1,
            """{"humanDecision":"Approved"}""",
            "corr-ast-004-outbox",
            "Assistance",
            occurredAtUtc ?? DateTime.UtcNow);
    }

    [Fact]
    public void RecordAttempt_Twice_IncrementsAttemptCount()
    {
        var message = CreateMessage();
        message.RecordFailure("First failure");
        message.RecordFailure("Second failure");
        Assert.Equal(2,message.AttemptCount);
        Assert.Equal("Second failure",message.LastError);
    }

    [Fact]
    public void RecordAttempt_LongError_TruncatesError()
    {
        var message = CreateMessage();
        var error = new string('X', 2500);
        message.RecordFailure(error);
        Assert.Equal(1,message.AttemptCount);
        Assert.NotNull(message.LastError);
        Assert.True(message.LastError!.Length <= 2000);
    }

    [Fact]
    public void RecordFailure_Twice_IncrementsAttemptCount()
    {
        var message = CreateMessage();
        message.RecordFailure("First failure");
        message.RecordFailure("Second failure");
        Assert.Equal(2,message.AttemptCount);
        Assert.Equal("Second failure",message.LastError);
    }

    [Fact]
    public void RecordFailure_TruncatesLongError()
    {
        var message = CreateMessage();
        var error = new string('X', 2500);
        message.RecordFailure(error);
        Assert.Equal(1,message.AttemptCount);
        Assert.NotNull(message.LastError);
        Assert.True(message.LastError!.Length <= 2000);
    }
}