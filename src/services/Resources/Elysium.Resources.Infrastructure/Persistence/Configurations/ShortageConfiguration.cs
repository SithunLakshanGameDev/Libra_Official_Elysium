using Elysium.Resources.Domain.Shortages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class ShortageConfiguration : IEntityTypeConfiguration<Shortage>
{
    public void Configure(EntityTypeBuilder<Shortage> builder)
    {
        builder.ToTable("Shortages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RequestedQuantity).HasPrecision(18, 4);
        builder.Property(x => x.AvailableQuantity).HasPrecision(18, 4);
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasIndex(x => x.AssistanceRequestId);
        builder.HasIndex(x => x.ResourceItemId);

        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken()
            .HasMaxLength(8)
            .IsRequired();
    }
}
