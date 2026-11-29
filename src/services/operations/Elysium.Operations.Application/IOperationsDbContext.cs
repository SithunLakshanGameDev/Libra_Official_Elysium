using Elysium.Operations.Domain.Shelters;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Elysium.Operations.Application;

// Abstraction so use-cases never depend on Infrastructure.
public interface IOperationsDbContext
{
    DbSet<Shelter> Shelters { get; }
    DbSet<ShelterFacility> ShelterFacilities { get; }
    DbSet<ShelterChangeLog> ShelterChangeLogs { get; }
    DbSet<ShelterAllocation> ShelterAllocations { get; }
    DbSet<ShelterAdministratorAssignment> ShelterAdministratorAssignments { get; }
    DbSet<Skill> Skills { get; }
    DbSet<Volunteer> Volunteers { get; }
    DbSet<VolunteerTask> VolunteerTasks { get; }
    DbSet<VolunteerTaskRequiredSkill> VolunteerTaskRequiredSkills { get; }
    DbSet<TaskAssignment> TaskAssignments { get; }
    ChangeTracker ChangeTracker { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}