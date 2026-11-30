using Elysium.Intelligence.Domain.Integration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Intelligence.Infrastructure.Persistence.Configurations;

internal sealed class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable("InboxMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasMaxLength(InboxMessage.MaxEventTypeLength).IsRequired();
        builder.Property(x => x.ConsumerName).HasMaxLength(InboxMessage.MaxConsumerNameLength).IsRequired();
        builder.HasIndex(x => new { x.MessageId, x.ConsumerName }).IsUnique();
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasMaxLength(OutboxMessage.MaxEventTypeLength).IsRequired();
        builder.Property(x => x.PayloadJson).IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(OutboxMessage.MaxCorrelationIdLength).IsRequired();
        builder.Property(x => x.Producer).HasMaxLength(OutboxMessage.MaxProducerLength).IsRequired();
        builder.Property(x => x.LastError).HasMaxLength(OutboxMessage.MaxLastErrorLength);
        builder.HasIndex(x => x.MessageId).IsUnique();
        builder.HasIndex(x => x.PublishedAtUtc);
        builder.Property(x => x.RowVersion).IsRowVersion();
    }
}
