using Elysium.Assistance.Domain.Alerts;
using Elysium.Assistance.Domain.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");

        builder.HasKey(alert => alert.Id);

        builder.Property(alert => alert.Id)
            .ValueGeneratedNever();

        builder.Property(alert => alert.CrisisId);

        builder.Property(alert => alert.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(alert => alert.Body)
            .HasMaxLength(8000)
            .IsRequired();

        builder.Property(alert => alert.Category)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(alert => alert.Severity)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(alert => alert.AffectedAreaIdsJson)
            .HasColumnName("AffectedAreaIdsJson")
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(alert => alert.LocationText)
            .HasMaxLength(500);

        builder.Property(alert => alert.IssuingAuthority)
            .HasMaxLength(200);

        builder.Property(alert => alert.PublishedAtUtc);

        builder.Property(alert => alert.ExpiresAtUtc);

        builder.Property(alert => alert.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(alert => alert.CreatedByUserId)
            .IsRequired();

        builder.Property(alert => alert.CreatedAtUtc)
            .IsRequired();

        builder.Property(alert => alert.UpdatedAtUtc)
            .IsRequired();

        builder.Property(alert => alert.RowVersion)
            .IsRowVersion();

        builder.HasOne<Crisis>()
            .WithMany()
            .HasForeignKey(alert => alert.CrisisId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(alert => alert.Status);

        builder.HasIndex(alert => alert.PublishedAtUtc);

        builder.HasIndex(alert => alert.ExpiresAtUtc);
    }
}