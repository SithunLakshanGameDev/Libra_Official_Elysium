using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Tests.Domain;

public sealed class AssistanceRequestEscalationTests
{
    [Theory]
    [InlineData(EscalationPriority.High)]
    [InlineData(EscalationPriority.Critical)]
    public void Constructor_WithValidValues_CreatesEscalation(
        EscalationPriority priority)
    {
        var requestId = Guid.NewGuid();
        var actorId = Guid.NewGuid();
        var escalatedAtUtc = DateTime.UtcNow;

        var escalation = new AssistanceRequestEscalation(
            requestId,
            priority,
            "The request requires supervisory review.",
            actorId,
            escalatedAtUtc);

        Assert.NotEqual(Guid.Empty, escalation.Id);
        Assert.Equal(
            requestId,
            escalation.AssistanceRequestId);
        Assert.Equal(priority, escalation.Priority);
        Assert.Equal(
            "The request requires supervisory review.",
            escalation.Reason);
        Assert.Equal(
            actorId,
            escalation.EscalatedByUserId);
        Assert.Equal(
            escalatedAtUtc,
            escalation.EscalatedAtUtc);
        Assert.False(escalation.IsResolved);
        Assert.Null(escalation.ResolvedByUserId);
        Assert.Null(escalation.ResolvedAtUtc);
        Assert.Null(escalation.Resolution);
    }

    [Fact]
    public void Constructor_WithEmptyRequestId_ThrowsException()
    {
        var action = () =>
            new AssistanceRequestEscalation(
                Guid.Empty,
                EscalationPriority.High,
                "The request requires supervisory review.",
                Guid.NewGuid(),
                DateTime.UtcNow);

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "assistanceRequestId",
            exception.ParamName);
    }

    [Fact]
    public void Constructor_WithInvalidPriority_ThrowsException()
    {
        var invalidPriority =
            (EscalationPriority)999;

        var action = () =>
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                invalidPriority,
                "The request requires supervisory review.",
                Guid.NewGuid(),
                DateTime.UtcNow);

        var exception = Assert.Throws<
            ArgumentOutOfRangeException>(action);

        Assert.Equal(
            "priority",
            exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyReason_ThrowsException(
        string reason)
    {
        var action = () =>
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                EscalationPriority.High,
                reason,
                Guid.NewGuid(),
                DateTime.UtcNow);

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "reason",
            exception.ParamName);
    }

    [Fact]
    public void Constructor_WithReasonAboveLimit_ThrowsException()
    {
        var action = () =>
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                EscalationPriority.High,
                new string('R', 1001),
                Guid.NewGuid(),
                DateTime.UtcNow);

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "reason",
            exception.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyActorId_ThrowsException()
    {
        var action = () =>
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                EscalationPriority.High,
                "The request requires supervisory review.",
                Guid.Empty,
                DateTime.UtcNow);

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "escalatedByUserId",
            exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNonUtcTimestamp_ThrowsException()
    {
        var action = () =>
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                EscalationPriority.High,
                "The request requires supervisory review.",
                Guid.NewGuid(),
                DateTime.Now);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Constructor_TrimsReason()
    {
        var escalation =
            new AssistanceRequestEscalation(
                Guid.NewGuid(),
                EscalationPriority.High,
                "  Supervisory review is required.  ",
                Guid.NewGuid(),
                DateTime.UtcNow);

        Assert.Equal(
            "Supervisory review is required.",
            escalation.Reason);
    }

    [Fact]
    public void Resolve_WithValidValues_ResolvesEscalation()
    {
        var escalatedAtUtc = DateTime.UtcNow;
        var resolvedAtUtc =
            escalatedAtUtc.AddMinutes(15);
        var resolverId = Guid.NewGuid();

        var escalation = CreateEscalation(
            escalatedAtUtc);

        escalation.Resolve(
            resolverId,
            "Additional resources were assigned.",
            resolvedAtUtc);

        Assert.True(escalation.IsResolved);
        Assert.Equal(
            resolverId,
            escalation.ResolvedByUserId);
        Assert.Equal(
            resolvedAtUtc,
            escalation.ResolvedAtUtc);
        Assert.Equal(
            "Additional resources were assigned.",
            escalation.Resolution);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_WithEmptyResolution_ThrowsException(
        string resolution)
    {
        var escalation = CreateEscalation();

        var action = () => escalation.Resolve(
            Guid.NewGuid(),
            resolution,
            DateTime.UtcNow.AddMinutes(5));

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "resolution",
            exception.ParamName);
        Assert.False(escalation.IsResolved);
    }

    [Fact]
    public void Resolve_WithResolutionAboveLimit_ThrowsException()
    {
        var escalation = CreateEscalation();

        var action = () => escalation.Resolve(
            Guid.NewGuid(),
            new string('R', 1001),
            DateTime.UtcNow.AddMinutes(5));

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "resolution",
            exception.ParamName);
        Assert.False(escalation.IsResolved);
    }

    [Fact]
    public void Resolve_WithEmptyResolverId_ThrowsException()
    {
        var escalation = CreateEscalation();

        var action = () => escalation.Resolve(
            Guid.Empty,
            "Additional resources were assigned.",
            DateTime.UtcNow.AddMinutes(5));

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "resolvedByUserId",
            exception.ParamName);
        Assert.False(escalation.IsResolved);
    }

    [Fact]
    public void Resolve_WithNonUtcTimestamp_ThrowsException()
    {
        var escalation = CreateEscalation();

        var action = () => escalation.Resolve(
            Guid.NewGuid(),
            "Additional resources were assigned.",
            DateTime.Now);

        Assert.Throws<ArgumentException>(action);
        Assert.False(escalation.IsResolved);
    }

    [Fact]
    public void Resolve_BeforeEscalationTime_ThrowsException()
    {
        var escalatedAtUtc = DateTime.UtcNow;
        var escalation = CreateEscalation(
            escalatedAtUtc);

        var action = () => escalation.Resolve(
            Guid.NewGuid(),
            "Additional resources were assigned.",
            escalatedAtUtc.AddSeconds(-1));

        var exception = Assert.Throws<
            ArgumentException>(action);

        Assert.Equal(
            "resolvedAtUtc",
            exception.ParamName);
        Assert.False(escalation.IsResolved);
    }

    [Fact]
    public void Resolve_Twice_ThrowsException()
    {
        var escalatedAtUtc = DateTime.UtcNow;
        var escalation = CreateEscalation(
            escalatedAtUtc);

        escalation.Resolve(
            Guid.NewGuid(),
            "Initial resolution.",
            escalatedAtUtc.AddMinutes(5));

        var action = () => escalation.Resolve(
            Guid.NewGuid(),
            "Second resolution.",
            escalatedAtUtc.AddMinutes(10));

        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void Resolve_TrimsResolution()
    {
        var escalatedAtUtc = DateTime.UtcNow;
        var escalation = CreateEscalation(
            escalatedAtUtc);

        escalation.Resolve(
            Guid.NewGuid(),
            "  Additional resources were assigned.  ",
            escalatedAtUtc.AddMinutes(5));

        Assert.Equal(
            "Additional resources were assigned.",
            escalation.Resolution);
    }

    [Theory]
    [InlineData(
        AssistanceRequestStatus.UnderReview)]
    [InlineData(
        AssistanceRequestStatus
            .AwaitingHumanDecision)]
    [InlineData(
        AssistanceRequestStatus.Approved)]
    [InlineData(
        AssistanceRequestStatus.Assigned)]
    [InlineData(
        AssistanceRequestStatus.InProgress)]
    [InlineData(
        AssistanceRequestStatus.Fulfilled)]
    public void Policy_WithEligibleStatus_ReturnsTrue(
        AssistanceRequestStatus status)
    {
        Assert.True(
            AssistanceRequestEscalationPolicy
                .CanEscalate(status));
    }

    [Theory]
    [InlineData(
        AssistanceRequestStatus.Submitted)]
    [InlineData(
        AssistanceRequestStatus.Rejected)]
    [InlineData(
        AssistanceRequestStatus.Closed)]
    [InlineData(
        AssistanceRequestStatus.Cancelled)]
    public void Policy_WithIneligibleStatus_ReturnsFalse(
        AssistanceRequestStatus status)
    {
        Assert.False(
            AssistanceRequestEscalationPolicy
                .CanEscalate(status));
    }

    private static AssistanceRequestEscalation
        CreateEscalation(
            DateTime? escalatedAtUtc = null)
    {
        return new AssistanceRequestEscalation(
            Guid.NewGuid(),
            EscalationPriority.High,
            "The request requires supervisory review.",
            Guid.NewGuid(),
            escalatedAtUtc ?? DateTime.UtcNow);
    }
}