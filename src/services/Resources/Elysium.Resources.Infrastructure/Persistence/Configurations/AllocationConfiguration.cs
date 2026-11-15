using Elysium.Resources.Domain.Allocations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Elysium.Resources.Infrastructure.Persistence.Configurations;

internal sealed class AllocationConfiguration : IEntityTypeConfiguration<Allocation>
{
    public void Configure(EntityTypeBuilder<Allocation> builder)
    {
        builder.ToTable("Allocations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Quantity).HasPrecision(18, 4);
        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasIndex(x => x.ReservationId);
        builder.HasIndex(x => x.AssistanceRequestId);

        builder.Property(x => x.RowVersion)
            .IsConcurrencyToken()
            .HasMaxLength(8)
            .IsRequired();
    }
}
