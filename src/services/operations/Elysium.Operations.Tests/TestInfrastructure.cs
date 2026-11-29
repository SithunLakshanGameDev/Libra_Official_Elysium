using Elysium.Operations.Application;
using Elysium.Operations.Application.Events;
using Elysium.Operations.Application.Security;
using Elysium.Operations.Domain.Shelters;
using Elysium.Operations.Domain.Volunteers;
using Elysium.Operations.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Tests;

internal sealed class TestCurrentUser : ICurrentUser
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public bool IsAuthenticated => UserId is not null;
    public HashSet<string> Roles { get; } = [];

    public bool IsInAnyRole(params string[] roles) => roles.Any(Roles.Contains);
}

internal sealed class NoOpEventPublisher : IEventPublisher
{
    public List<object> Events { get; } = [];
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        Events.Add(message);
        return Task.CompletedTask;
    }
}

internal static class TestDb
{
    public static OperationsDbContext Create(string name)
    {
        var opts = new DbContextOptionsBuilder<OperationsDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new OperationsDbContext(opts);
    }

    public static async Task<(Skill Skill, Volunteer Volunteer)> SeedVerifiedVolunteerAsync(
        IOperationsDbContext db, Guid userId)
    {
        var skill = new Skill("First Aid", "Basic first aid");
        db.Skills.Add(skill);
        var volunteer = new Volunteer(userId, "Test Volunteer", "555-0100");
        volunteer.Verify(Guid.NewGuid());
        volunteer.AddSkill(skill.Id);
        db.Volunteers.Add(volunteer);
        await db.SaveChangesAsync();
        return (skill, volunteer);
    }

    public static async Task<Shelter> SeedOpenShelterAsync(IOperationsDbContext db, string name = "Test Shelter", int capacity = 40)
    {
        var shelter = new Shelter(name, "100 Test Rd", null, null, capacity);
        shelter.Open();
        db.Shelters.Add(shelter);
        await db.SaveChangesAsync();
        return shelter;
    }

    public static VolunteerTask SeedPublishedOpportunity(
        IOperationsDbContext db, Guid actor, int capacity = 2, Guid? skillId = null,
        DateTime? startUtc = null)
    {
        var start = startUtc ?? DateTime.UtcNow.AddDays(2);
        var task = new VolunteerTask(
            "Food packing", "Pack relief boxes", skillId, null, start, start.AddHours(4), actor,
            category: "Logistics", capacity: capacity);
        task.Publish();
        db.VolunteerTasks.Add(task);
        return task;
    }
}