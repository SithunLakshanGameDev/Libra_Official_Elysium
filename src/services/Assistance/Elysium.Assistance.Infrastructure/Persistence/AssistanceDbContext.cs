using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Domain.OperationalAreas;
using Microsoft.EntityFrameworkCore;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;

namespace Elysium.Assistance.Infrastructure.Persistence;

public sealed class AssistanceDbContext : DbContext
{
    public AssistanceDbContext(
        DbContextOptions<AssistanceDbContext> options)
        : base(options){}

    public DbSet<Crisis> Crises => Set<Crisis>();

    public DbSet<OperationalArea> OperationalAreas =>
        Set<OperationalArea>();

    public DbSet<AssistanceRequest> AssistanceRequests =>
        Set<AssistanceRequest>();

    public DbSet<AssistanceRequestStatusHistory>
        AssistanceRequestStatusHistory =>
            Set<AssistanceRequestStatusHistory>();

    public DbSet<EvidenceMetadata> EvidenceMetadata =>
    Set<EvidenceMetadata>();

    public DbSet<AssistanceRequestEscalation>
    AssistanceRequestEscalations =>
        Set<AssistanceRequestEscalation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AssistanceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}