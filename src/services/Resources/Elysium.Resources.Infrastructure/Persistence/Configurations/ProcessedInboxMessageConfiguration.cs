using Elysium.Resources.Domain.Integration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class ProcessedInboxMessageConfiguration : IEntityTypeConfiguration<ProcessedInboxMessage>
{
    public void Configure(EntityTypeBuilder<ProcessedInboxMessage> builder)
    {
        builder.ToTable("ProcessedInboxMessages");
        builder.HasKey(x => x.MessageId);
        builder.Property(x => x.EventType).HasMaxLength(128).IsRequired();
    }
}