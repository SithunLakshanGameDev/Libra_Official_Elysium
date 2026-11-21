using Elysium.Resources.Domain.StockBalances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalances");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.ResourceItemId, x.InventoryLocationId }).IsUnique();

        builder.Property(x => x.QuantityOnHand).HasPrecision(18, 4);
        builder.Property(x => x.QuantityReserved).HasPrecision(18, 4);
        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken()
            .HasMaxLength(8)
            .IsRequired();
    }
}