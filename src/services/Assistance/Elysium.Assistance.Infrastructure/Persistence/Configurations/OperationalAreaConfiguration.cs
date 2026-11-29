using Elysium.Assistance.Domain.Crises;
using Elysium.Assistance.Domain.OperationalAreas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class OperationalAreaConfiguration
    : IEntityTypeConfiguration<OperationalArea>
{
    public void Configure(
        EntityTypeBuilder<OperationalArea> builder)
    {
        builder.ToTable("OperationalAreas");

        builder.HasKey(area => area.Id);

        builder.Property(area => area.Id)
            .ValueGeneratedNever();

        builder.Property(area => area.CrisisId)
            .IsRequired();

        builder.Property(area => area.Title)
            .HasColumnName("Title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(area => area.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(area => area.Severity)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(area => area.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(area => area.IsPublic)
            .IsRequired();

        builder.Property(area => area.Latitude)
            .HasPrecision(9, 6)
            .IsRequired();

        builder.Property(area => area.Longitude)
            .HasPrecision(9, 6)
            .IsRequired();

        builder.Property(area => area.RadiusMetres)
            .IsRequired();

        builder.Property(area => area.CreatedByUserId)
            .IsRequired();

        builder.Property(area => area.CreatedAtUtc)
            .IsRequired();

        builder.Property(area => area.UpdatedAtUtc)
            .IsRequired();

        builder.Property(area => area.RowVersion)
            .IsRowVersion();

        builder.HasOne<Crisis>()
            .WithMany()
            .HasForeignKey(area => area.CrisisId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(area => area.CrisisId);

        builder.HasIndex(area => new
        {
            area.CrisisId,
            area.Title
        })
        .IsUnique();

        builder.HasIndex(area => new
        {
            area.Status,
            area.IsPublic
        });
    }
}