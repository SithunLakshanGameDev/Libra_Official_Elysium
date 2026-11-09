using Elysium.Assistance.Domain.AssistanceRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class AssistanceRequestStatusHistoryConfiguration
    : IEntityTypeConfiguration<AssistanceRequestStatusHistory>
{
    public void Configure(
        EntityTypeBuilder<AssistanceRequestStatusHistory> builder)
    {
        builder.ToTable(
            "AssistanceRequestStatusHistory");

        builder.HasKey(history => history.Id);

        builder.Property(history => history.Id)
            .ValueGeneratedNever();

        builder.Property(
                history => history.AssistanceRequestId)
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

        builder.HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(
                history => history.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(
            history => history.AssistanceRequestId);

        builder.HasIndex(history => history.ChangedAtUtc);

        builder.HasIndex(history => new
        {
            history.AssistanceRequestId,
            history.ChangedAtUtc
        });
    }
}