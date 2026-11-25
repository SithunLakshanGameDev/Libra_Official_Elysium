using Elysium.Assistance.Domain.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class InboxMessageConfiguration
    : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(
        EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable(
            "InboxMessages");

        builder.HasKey(
            item => item.Id);

        builder.Property(
                item => item.MessageId)
            .IsRequired();

        builder.Property(
                item => item.EventType)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(
                item => item.ConsumerName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(
                item => item.RowVersion)
            .IsRowVersion();

        builder.HasIndex(
                item =>
                    new
                    {
                        item.MessageId,
                        item.ConsumerName
                    })
            .IsUnique();
    }
}