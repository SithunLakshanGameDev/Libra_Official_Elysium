using Elysium.Assistance.Domain.AssistanceRequests;
using Elysium.Assistance.Domain.AssistanceRequests.Escalations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AssistanceRequestEscalationConfiguration
    : IEntityTypeConfiguration<AssistanceRequestEscalation>
{
    public void Configure(
        EntityTypeBuilder<AssistanceRequestEscalation> builder)
    {
        builder.ToTable("AssistanceRequestEscalations");

        builder.HasKey(escalation => escalation.Id);

        builder.Property(escalation => escalation.Id)
            .ValueGeneratedNever();

        builder.Property(escalation =>
                escalation.AssistanceRequestId)
            .IsRequired();

        builder.Property(escalation => escalation.Priority)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(escalation => escalation.Reason)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(escalation =>
                escalation.EscalatedByUserId)
            .IsRequired();

        builder.Property(escalation =>
                escalation.EscalatedAtUtc)
            .IsRequired();

        builder.Property(escalation =>
            escalation.ResolvedByUserId);

        builder.Property(escalation =>
            escalation.ResolvedAtUtc);

        builder.Property(escalation => escalation.Resolution)
            .HasMaxLength(1000);

        builder.HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(escalation =>
                escalation.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(escalation =>
            escalation.AssistanceRequestId);

        builder.HasIndex(escalation =>
            escalation.EscalatedByUserId);

        builder.HasIndex(escalation =>
            escalation.ResolvedByUserId);

        builder.HasIndex(escalation => new
        {
            escalation.AssistanceRequestId,
            escalation.EscalatedAtUtc
        });

        builder.HasIndex(escalation =>
        escalation.AssistanceRequestId)
            .IsUnique()
            .HasFilter("[ResolvedAtUtc] IS NULL")
            .HasDatabaseName(
                "UX_AssistanceRequestEscalations_OpenRequest");
    }
}