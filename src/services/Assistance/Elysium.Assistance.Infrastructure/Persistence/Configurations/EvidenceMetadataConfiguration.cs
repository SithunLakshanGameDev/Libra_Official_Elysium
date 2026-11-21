using Elysium.Assistance.Domain.AssistanceRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class EvidenceMetadataConfiguration
    : IEntityTypeConfiguration<EvidenceMetadata>
{
    public void Configure(
        EntityTypeBuilder<EvidenceMetadata> builder)
    {
        builder.ToTable("EvidenceMetadata");

        builder.HasKey(evidence => evidence.Id);

        builder.Property(evidence => evidence.Id)
            .ValueGeneratedNever();

        builder.Property(evidence =>
                evidence.AssistanceRequestId)
            .IsRequired();

        builder.Property(evidence => evidence.FileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(evidence => evidence.ContentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(evidence => evidence.FileSizeBytes)
            .IsRequired();

        builder.Property(evidence =>
                evidence.StorageReference)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(evidence => evidence.Description)
            .HasMaxLength(500);

        builder.Property(evidence =>
                evidence.UploadedByUserId)
            .IsRequired();

        builder.Property(evidence => evidence.UploadedAtUtc)
            .IsRequired();

        builder.HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(evidence =>
                evidence.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(evidence =>
            evidence.AssistanceRequestId);

        builder.HasIndex(evidence =>
            evidence.UploadedByUserId);

        builder.HasIndex(evidence => new
        {
            evidence.AssistanceRequestId,
            evidence.UploadedAtUtc
        });
    }
}