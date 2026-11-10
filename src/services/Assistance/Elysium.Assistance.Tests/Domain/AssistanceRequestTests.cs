using Elysium.Assistance.Domain.AssistanceRequests;

namespace Elysium.Assistance.Tests.Domain;

public sealed class AssistanceRequestTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesSubmittedRequest()
    {
        var crisisId = Guid.NewGuid();
        var requesterUserId = Guid.NewGuid();

        var request = new AssistanceRequest(
            crisisId,
            requesterUserId,
            "AST-2026-0001",
            "Medical",
            "Urgent medicine is required.",
            4);

        Assert.NotEqual(Guid.Empty, request.Id);
        Assert.Equal(crisisId, request.CrisisId);
        Assert.Equal(requesterUserId, request.RequesterUserId);
        Assert.Equal("AST-2026-0001", request.ReferenceNumber);
        Assert.Equal(AssistanceRequestStatus.Submitted, request.Status);
        Assert.Equal(4, request.PeopleAffected);
        Assert.Equal(DateTimeKind.Utc, request.SubmittedAtUtc.Kind);
    }

    [Fact]
    public void Constructor_WithZeroPeopleAffected_ThrowsException()
    {
        var action = () => new AssistanceRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "AST-2026-0002",
            "Medical",
            "Medicine is required.",
            0);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }

    [Fact]
    public void Constructor_WithEmptyRequesterId_ThrowsException()
    {
        var action = () => new AssistanceRequest(
            Guid.NewGuid(),
            Guid.Empty,
            "AST-2026-0003",
            "Shelter",
            "Temporary shelter is required.",
            2);

        Assert.Throws<ArgumentException>(action);
    }
}
