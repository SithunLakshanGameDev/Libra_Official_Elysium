using Elysium.Operations.Application;
using Elysium.Operations.Domain.Shelters;
using Elysium.Operations.Domain.Volunteers;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Infrastructure.Persistence;

public class OperationsDbContext(DbContextOptions<OperationsDbContext> options)
    : DbContext(options), IOperationsDbContext
{
    public const string Schema = "operations"; // own schema: no cross-service DB access

    public DbSet<Shelter> Shelters => Set<Shelter>();
    public DbSet<ShelterFacility> ShelterFacilities => Set<ShelterFacility>();
    public DbSet<ShelterChangeLog> ShelterChangeLogs => Set<ShelterChangeLog>();
    public DbSet<ShelterAllocation> ShelterAllocations => Set<ShelterAllocation>();
    public DbSet<ShelterAdministratorAssignment> ShelterAdministratorAssignments => Set<ShelterAdministratorAssignment>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<VolunteerSkill> VolunteerSkills => Set<VolunteerSkill>();
    public DbSet<VolunteerAvailability> VolunteerAvailabilities => Set<VolunteerAvailability>();
    public DbSet<VolunteerTask> VolunteerTasks => Set<VolunteerTask>();
    public DbSet<VolunteerTaskRequiredSkill> VolunteerTaskRequiredSkills => Set<VolunteerTaskRequiredSkill>();
    public DbSet<TaskAssignment> TaskAssignments => Set<TaskAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OperationsDbContext).Assembly);
    }
}