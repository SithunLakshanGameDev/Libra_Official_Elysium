using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Volunteers;
using Elysium.Operations.Domain.Common;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.Extensions.Logging.Abstractions;

namespace Elysium.Operations.Tests.Application;

public sealed class OpportunityAcceptTests
{
    [Fact]
    public async Task Accept_rejects_unverified_volunteer()
    {
        await using var db = TestDb.Create(nameof(Accept_rejects_unverified_volunteer));
        var userId = Guid.NewGuid();
        var volunteer = new Volunteer(userId, "Pending User", null);
        db.Volunteers.Add(volunteer);
        var task = TestDb.SeedPublishedOpportunity(db, Guid.NewGuid());
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = userId };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<ForbiddenException>(() => svc.AcceptAsync(task.Id));
    }

    [Fact]
    public async Task Accept_rejects_closed_opportunity()
    {
        await using var db = TestDb.Create(nameof(Accept_rejects_closed_opportunity));
        var userId = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, userId);
        var task = TestDb.SeedPublishedOpportunity(db, Guid.NewGuid());
        task.Close();
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = userId };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<InvalidStateException>(() => svc.AcceptAsync(task.Id));
    }

    [Fact]
    public async Task Accept_rejects_duplicate_active_assignment()
    {
        await using var db = TestDb.Create(nameof(Accept_rejects_duplicate_active_assignment));
        var userId = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, userId);
        var task = TestDb.SeedPublishedOpportunity(db, Guid.NewGuid());
        db.TaskAssignments.Add(new TaskAssignment(task.Id, volunteer.Id, userId));
        task.ReserveSlot();
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = userId };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<ConflictException>(() => svc.AcceptAsync(task.Id));
    }

    [Fact]
    public async Task Accept_rejects_when_at_capacity()
    {
        await using var db = TestDb.Create(nameof(Accept_rejects_when_at_capacity));
        var actor = Guid.NewGuid();
        var task = TestDb.SeedPublishedOpportunity(db, actor, capacity: 1);

        var v1 = new Volunteer(Guid.NewGuid(), "One", null);
        v1.Verify(actor);
        var v2User = Guid.NewGuid();
        var v2 = new Volunteer(v2User, "Two", null);
        v2.Verify(actor);
        db.Volunteers.AddRange(v1, v2);
        db.TaskAssignments.Add(new TaskAssignment(task.Id, v1.Id, actor));
        task.ReserveSlot();
        await db.SaveChangesAsync();

        var current = new TestCurrentUser { UserId = v2User };
        var svc = new OpportunityService(db, current, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<CapacityExceededException>(() => svc.AcceptAsync(task.Id));
    }

    [Fact]
    public async Task Confirm_is_coordinator_only()
    {
        await using var db = TestDb.Create(nameof(Confirm_is_coordinator_only));
        var coordinator = Guid.NewGuid();
        var volunteerUser = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, volunteerUser);
        var task = TestDb.SeedPublishedOpportunity(db, coordinator);
        var assignment = new TaskAssignment(task.Id, volunteer.Id, volunteerUser);
        db.TaskAssignments.Add(assignment);
        task.ReserveSlot();
        await db.SaveChangesAsync();

        var volunteerClient = new TestCurrentUser { UserId = volunteerUser };
        var svc = new OpportunityService(db, volunteerClient, new NoOpEventPublisher(), NullLogger<OpportunityService>.Instance);

        await Assert.ThrowsAsync<ForbiddenException>(() => svc.ConfirmAssignmentAsync(assignment.Id));
    }

    [Fact]
    public async Task Confirm_succeeds_for_coordinator()
    {
        await using var db = TestDb.Create(nameof(Confirm_succeeds_for_coordinator));
        var coordinator = Guid.NewGuid();
        var volunteerUser = Guid.NewGuid();
        var (_, volunteer) = await TestDb.SeedVerifiedVolunteerAsync(db, volunteerUser);
        var task = TestDb.SeedPublishedOpportunity(db, coordinator);
        var assignment = new TaskAssignment(task.Id, volunteer.Id, volunteerUser);
        db.TaskAssignments.Add(assignment);
        task.ReserveSlot();
        await db.SaveChangesAsync();

        var events = new NoOpEventPublisher();
        var current = new TestCurrentUser { UserId = coordinator };
        current.Roles.Add(Elysium.Operations.Application.Security.Roles.VolunteerCoordinator);
        var svc = new OpportunityService(db, current, events, NullLogger<OpportunityService>.Instance);

        var result = await svc.ConfirmAssignmentAsync(assignment.Id);

        Assert.Equal(nameof(AssignmentStatus.Confirmed), result.Status);
        Assert.Contains(events.Events, e => e.GetType().Name == "VolunteerAssignmentConfirmedEvent");
    }
}