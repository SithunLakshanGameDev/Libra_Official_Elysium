using Elysium.Assistance.Domain.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Assistance.Infrastructure.Persistence.Configurations;

public sealed class OutboxMessageConfiguration
    : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(
        EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(message => message.Id);

        builder.Property(message => message.Id)
            .ValueGeneratedNever();

        builder.Property(message => message.EventId)
            .IsRequired();

        builder.Property(message => message.EventType)
            .HasMaxLength(
                OutboxMessage.MaxEventTypeLength)
            .IsRequired();

        builder.Property(message => message.EventVersion)
            .IsRequired();

        builder.Property(message => message.PayloadJson)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(message => message.CorrelationId)
            .HasMaxLength(
                OutboxMessage.MaxCorrelationIdLength)
            .IsRequired();

        builder.Property(message => message.Producer)
            .HasMaxLength(
                OutboxMessage.MaxProducerLength)
            .IsRequired();

        builder.Property(message => message.OccurredAtUtc)
            .IsRequired();

        builder.Property(message => message.PublishedAtUtc);

        builder.Property(message => message.AttemptCount)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(message => message.LastError)
            .HasMaxLength(
                OutboxMessage.MaxLastErrorLength);

        builder.HasIndex(message => message.EventId)
            .IsUnique();

        builder.HasIndex(message => new
        {
            message.PublishedAtUtc,
            message.OccurredAtUtc
        });

        builder.HasIndex(message =>
            message.CorrelationId);
    }
}