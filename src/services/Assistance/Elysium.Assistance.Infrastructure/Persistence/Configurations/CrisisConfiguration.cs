using Elysium.Assistance.Domain.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class CrisisConfiguration
    : IEntityTypeConfiguration<Crisis>
{
    public void Configure(EntityTypeBuilder<Crisis> builder)
    {
        builder.ToTable("Crises");

        builder.HasKey(crisis => crisis.Id);

        builder.Property(crisis => crisis.Id)
            .ValueGeneratedNever();

        builder.Property(crisis => crisis.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(crisis => crisis.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(crisis => crisis.Category)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(crisis => crisis.Severity)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(crisis => crisis.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(crisis => crisis.StartedAtUtc)
            .IsRequired();

        builder.Property(crisis => crisis.EndedAtUtc);

        builder.Property(crisis => crisis.CreatedAtUtc)
            .IsRequired();

        builder.Property(crisis => crisis.UpdatedAtUtc)
            .IsRequired();

        builder.Property(crisis => crisis.CreatedByUserId)
            .IsRequired();

        builder.Property(crisis => crisis.RowVersion)
            .IsRowVersion();

        builder.HasIndex(crisis => crisis.Status);

        builder.HasIndex(crisis => crisis.StartedAtUtc);

        builder.HasIndex(crisis => crisis.CreatedAtUtc);
    }
}