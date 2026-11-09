using Elysium.Intelligence.Domain.Auditing;
using Elysium.Intelligence.Domain.Notifications;
using Elysium.Intelligence.Domain.Reviews;

namespace Elysium.Intelligence.Tests.Domain;

public sealed class RecordTests
{
    [Fact]
    public void HumanReview_WithMissingReviewer_ThrowsException()
    {
        var action = () => new HumanReview(
            Guid.NewGuid(),
            Guid.Empty,
            ReviewDecision.Approved,
            reviewerIsAuthorised: true);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void NotificationAttempt_WithValidValues_RecordsTheAttempt()
    {
        var attempt = new NotificationAttempt(
            NotificationChannel.Email,
            "coordinator@example.com",
            NotificationDeliveryStatus.Pending,
            "local",
            attemptCount: 2,
            "AssistanceRequest",
            Guid.NewGuid(),
            "Priority recommendation is awaiting review.");

        Assert.Equal(NotificationChannel.Email, attempt.Channel);
        Assert.Equal(2, attempt.AttemptCount);
        Assert.Equal(NotificationDeliveryStatus.Pending, attempt.Status);
        Assert.Equal(DateTimeKind.Utc, attempt.CreatedAtUtc.Kind);
    }

    [Fact]
    public void NotificationAttempt_WithNonPositiveAttemptCount_ThrowsException()
    {
        var action = () => new NotificationAttempt(
            NotificationChannel.Sms,
            "0770000000",
            NotificationDeliveryStatus.Failed,
            "local",
            attemptCount: 0,
            "AssistanceRequest",
            Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void AuditRecord_WithValidValues_IsAppendOnlyAtConstruction()
    {
        var subjectId = Guid.NewGuid();
        var record = new AuditRecord(
            Guid.NewGuid(),
            "recommendation.recorded",
            "AssistanceRequest",
            subjectId,
            "provider=rule-based");

        Assert.Equal(subjectId, record.SubjectId);
        Assert.Equal("recommendation.recorded", record.Action);
        Assert.Equal(DateTimeKind.Utc, record.OccurredAtUtc.Kind);
    }

    [Fact]
    public void AuditRecord_WithBlankPayload_ThrowsException()
    {
        var action = () => new AuditRecord(
            Guid.NewGuid(),
            "recommendation.recorded",
            "AssistanceRequest",
            Guid.NewGuid(),
            " ");

        Assert.Throws<ArgumentException>(action);
    }
}
