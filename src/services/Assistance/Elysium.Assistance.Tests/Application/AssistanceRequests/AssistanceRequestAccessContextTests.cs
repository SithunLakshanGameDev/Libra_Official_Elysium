using Elysium.Assistance.Application.AssistanceRequests.Models;

namespace Elysium.Assistance.Tests.Application.AssistanceRequests;

public sealed class AssistanceRequestAccessContextTests
{
    [Fact]
    public void CanReadRequest_WhenUserOwnsRequest_ReturnsTrue()
    {
        var userId = Guid.NewGuid();

        var context = CreateContext(userId);

        var result = context.CanReadRequest(
            requesterUserId: userId,
            crisisId: Guid.NewGuid(),
            operationalAreaId: null);

        Assert.True(result);
    }

    [Fact]
    public void CanReadRequest_WhenUserCanReadAll_ReturnsTrue()
    {
        var context = CreateContext(
            Guid.NewGuid(),
            canReadAll: true);

        var result = context.CanReadRequest(
            requesterUserId: Guid.NewGuid(),
            crisisId: Guid.NewGuid(),
            operationalAreaId: Guid.NewGuid());

        Assert.True(result);
    }

    [Fact]
    public void CanReadRequest_WhenCrisisIsPermitted_ReturnsTrue()
    {
        var crisisId = Guid.NewGuid();

        var context = CreateContext(
            Guid.NewGuid(),
            permittedCrisisIds:
                new HashSet<Guid> { crisisId });

        var result = context.CanReadRequest(
            requesterUserId: Guid.NewGuid(),
            crisisId: crisisId,
            operationalAreaId: null);

        Assert.True(result);
    }

    [Fact]
    public void CanReadRequest_WhenOperationalAreaIsPermitted_ReturnsTrue()
    {
        var operationalAreaId = Guid.NewGuid();

        var context = CreateContext(
            Guid.NewGuid(),
            permittedOperationalAreaIds:
                new HashSet<Guid>
                {
                    operationalAreaId
                });

        var result = context.CanReadRequest(
            requesterUserId: Guid.NewGuid(),
            crisisId: Guid.NewGuid(),
            operationalAreaId: operationalAreaId);

        Assert.True(result);
    }

    [Fact]
    public void CanReadRequest_WhenNoRuleAllowsAccess_ReturnsFalse()
    {
        var context = CreateContext(Guid.NewGuid());

        var result = context.CanReadRequest(
            requesterUserId: Guid.NewGuid(),
            crisisId: Guid.NewGuid(),
            operationalAreaId: Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public void CanReadRequest_WhenAreaScopeExistsButRequestHasNoArea_ReturnsFalse()
    {
        var context = CreateContext(
            Guid.NewGuid(),
            permittedOperationalAreaIds:
                new HashSet<Guid>
                {
                    Guid.NewGuid()
                });

        var result = context.CanReadRequest(
            requesterUserId: Guid.NewGuid(),
            crisisId: Guid.NewGuid(),
            operationalAreaId: null);

        Assert.False(result);
    }

    private static AssistanceRequestAccessContext CreateContext(
        Guid userId,
        bool canReadAll = false,
        IReadOnlySet<Guid>? permittedCrisisIds = null,
        IReadOnlySet<Guid>? permittedOperationalAreaIds = null)
    {
        return new AssistanceRequestAccessContext(
            userId,
            canReadAll,
            permittedCrisisIds
                ?? new HashSet<Guid>(),
            permittedOperationalAreaIds
                ?? new HashSet<Guid>());
    }
}