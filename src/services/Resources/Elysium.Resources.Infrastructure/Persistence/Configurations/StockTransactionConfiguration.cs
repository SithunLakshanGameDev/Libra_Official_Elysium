using Elysium.Resources.Domain.StockTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class StockTransactionConfiguration : IEntityTypeConfiguration<StockTransaction>
{
    public void Configure(EntityTypeBuilder<StockTransaction> builder)
    {
        builder.ToTable("StockTransactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SignedQuantity).HasPrecision(18, 4);
        builder.Property(x => x.Reference).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.Property(x => x.TransactionType).HasConversion<int>();

        builder.HasIndex(x => new { x.ResourceItemId, x.InventoryLocationId, x.RecordedAtUtc });
    }
}
