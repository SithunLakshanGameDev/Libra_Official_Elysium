using Elysium.Operations.Application.Common;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Application.Shelters;
using Elysium.Operations.Domain.Shelters;

namespace Elysium.Operations.Tests.Application;

public sealed class ShelterAdministratorScopingTests
{
    [Fact]
    public async Task Shelter_administrator_denied_allocation_on_unassigned_shelter()
    {
        await using var db = TestDb.Create(nameof(Shelter_administrator_denied_allocation_on_unassigned_shelter));
        var shelter = new Shelter("Alpha", "1 Main St", null, null, 50);
        shelter.Open();
        db.Shelters.Add(shelter);
        await db.SaveChangesAsync();

        var sa = new TestCurrentUser { UserId = Guid.NewGuid() };
        sa.Roles.Add(Roles.ShelterAdministrator);
        var svc = new AllocationService(db, sa);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            svc.AllocateAsync(shelter.Id, new AllocateRequest(2, null)));
    }

    [Fact]
    public async Task Assigned_shelter_administrator_can_allocate_on_their_shelter()
    {
        await using var db = TestDb.Create(nameof(Assigned_shelter_administrator_can_allocate_on_their_shelter));
        var shelter = new Shelter("Beta", "2 Main St", null, null, 50);
        shelter.Open();
        db.Shelters.Add(shelter);

        var saUserId = Guid.NewGuid();
        db.ShelterAdministratorAssignments.Add(
            new ShelterAdministratorAssignment(shelter.Id, saUserId, Guid.NewGuid()));
        await db.SaveChangesAsync();

        var sa = new TestCurrentUser { UserId = saUserId };
        sa.Roles.Add(Roles.ShelterAdministrator);
        var svc = new AllocationService(db, sa);

        var result = await svc.AllocateAsync(shelter.Id, new AllocateRequest(3, null));
        Assert.Equal(3, result.Allocation.People);
        Assert.Equal(3, result.Occupancy);
    }

    [Fact]
    public async Task Emergency_coordinator_can_assign_shelter_administrator()
    {
        await using var db = TestDb.Create(nameof(Emergency_coordinator_can_assign_shelter_administrator));
        var shelter = new Shelter("Gamma", "3 Main St", null, null, 20);
        db.Shelters.Add(shelter);
        await db.SaveChangesAsync();

        var ecId = Guid.NewGuid();
        var assignee = Guid.NewGuid();
        var ec = new TestCurrentUser { UserId = ecId };
        ec.Roles.Add(Roles.EmergencyCoordinator);

        var shelterSvc = new ShelterService(db, ec);
        var dto = await shelterSvc.AssignAdministratorAsync(shelter.Id, assignee);

        Assert.True(dto.IsActive);
        Assert.Equal(assignee, dto.UserId);
        Assert.Equal(shelter.Id, dto.ShelterId);
    }
}