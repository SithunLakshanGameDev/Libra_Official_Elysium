using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Volunteers;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.Extensions.Logging.Abstractions;

namespace Elysium.Operations.Tests.Application;

public sealed class OpportunityCancelTests
{
    [Fact]
    public async Task Volunteer_can_cancel_before_start()
    {
        await using var db = TestDb.Create(nameof(Volunteer_can_cancel_before_start));
        var userId = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, userId);
        var task = TestDb.SeedPublishedOpportunity(db, Guid.NewGuid());
        var assignment = new TaskAssignment(task.Id, volunteer.Id, userId);
        db.TaskAssignments.Add(assignment);
        task.ReserveSlot();
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = userId };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        var result = await svc.CancelMyAssignmentAsync(assignment.Id, new CancelAssignmentRequest("Schedule conflict"));

        Assert.Equal(nameof(AssignmentStatus.Cancelled), result.Status);
        Assert.Equal(0, task.HeldCount);
    }

    [Fact]
    public async Task Volunteer_cannot_cancel_after_start()
    {
        await using var db = TestDb.Create(nameof(Volunteer_cannot_cancel_after_start));
        var userId = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, userId);
        var task = TestDb.SeedPublishedOpportunity(db, Guid.NewGuid(), startUtc: DateTime.UtcNow.AddHours(-1));
        var assignment = new TaskAssignment(task.Id, volunteer.Id, userId);
        assignment.Confirm();
        db.TaskAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = userId };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<InvalidStateException>(() =>
            svc.CancelMyAssignmentAsync(assignment.Id, new CancelAssignmentRequest("Too late")));
    }
}