using Elysium.Assistance.Domain.Alerts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AlertRevisionConfiguration
    : IEntityTypeConfiguration<AlertRevision>
{
    public void Configure(EntityTypeBuilder<AlertRevision> builder)
    {
        builder.ToTable("AlertRevisions");

        builder.HasKey(revision => revision.Id);

        builder.Property(revision => revision.Id)
            .ValueGeneratedNever();

        builder.Property(revision => revision.AlertId)
            .IsRequired();

        builder.Property(revision => revision.ChangedByUserId)
            .IsRequired();

        builder.Property(revision => revision.ChangedAtUtc)
            .IsRequired();

        builder.Property(revision => revision.ChangeSummary)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(revision => revision.SnapshotJson)
            .IsRequired();

        builder.HasOne<Alert>()
            .WithMany()
            .HasForeignKey(revision => revision.AlertId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(revision => revision.AlertId);

        builder.HasIndex(revision => revision.ChangedAtUtc);
    }
}