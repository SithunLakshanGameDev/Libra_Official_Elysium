using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Domain.OperationalAreas;
using Microsoft.EntityFrameworkCore;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using Elysium.Assistance.Domain.AssistanceRequests.AiReviews;
using Elysium.Assistance.Domain.IntegrationEvents;

namespace Elysium.Assistance.Infrastructure.Persistence;

public sealed class AssistanceDbContext : DbContext
{
    public AssistanceDbContext(
        DbContextOptions<AssistanceDbContext> options)
        : base(options){}

    public DbSet<Crisis> Crises => Set<Crisis>();

    public DbSet<CrisisStatusHistory> CrisisStatusHistory =>
        Set<CrisisStatusHistory>();

    public DbSet<OperationalArea> OperationalAreas =>
        Set<OperationalArea>();

    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<AlertRevision> AlertRevisions => Set<AlertRevision>();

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

    public DbSet<AssistanceRequestAiRecommendation>
    AssistanceRequestAiRecommendations =>
        Set<AssistanceRequestAiRecommendation>();

    public DbSet<AssistanceRequestAiReview>
        AssistanceRequestAiReviews =>
            Set<AssistanceRequestAiReview>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AssistanceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<OutboxMessage> OutboxMessages =>
    Set<OutboxMessage>();

    public DbSet<InboxMessage> InboxMessages =>
    Set<InboxMessage>();
}