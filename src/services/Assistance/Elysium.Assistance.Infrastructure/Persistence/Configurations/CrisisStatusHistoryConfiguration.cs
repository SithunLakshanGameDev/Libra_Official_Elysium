using Elysium.Assistance.Domain.Crises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class CrisisStatusHistoryConfiguration
    : IEntityTypeConfiguration<CrisisStatusHistory>
{
    public void Configure(EntityTypeBuilder<CrisisStatusHistory> builder)
    {
        builder.ToTable("CrisisStatusHistory");

        builder.HasKey(history => history.Id);

        builder.Property(history => history.Id)
            .ValueGeneratedNever();

        builder.Property(history => history.CrisisId)
            .IsRequired();

        builder.Property(history => history.FromStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(history => history.ToStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(history => history.Reason)
            .HasMaxLength(1000);

        builder.Property(history => history.ChangedByUserId)
            .IsRequired();

        builder.Property(history => history.ChangedAtUtc)
            .IsRequired();

        builder.HasOne<Crisis>()
            .WithMany()
            .HasForeignKey(history => history.CrisisId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(history => history.CrisisId);

        builder.HasIndex(history => history.ChangedAtUtc);
    }
}