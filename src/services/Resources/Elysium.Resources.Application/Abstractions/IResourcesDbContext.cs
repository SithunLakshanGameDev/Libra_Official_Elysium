using Elysium.Resources.Domain.Allocations;
using Elysium.Resources.Domain.Dispatches;
using Elysium.Resources.Domain.InventoryLocations;
using Elysium.Resources.Domain.Integration;
using Elysium.Resources.Domain.Reservations;
using Elysium.Resources.Domain.ResourceItems;
using Elysium.Resources.Domain.Shortages;
using Elysium.Resources.Domain.StockBalances;
using Elysium.Resources.Domain.StockTransactions;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Application.Abstractions;

public interface IResourcesDbContext
{
    DbSet<ResourceItem> ResourceItems { get; }

    DbSet<InventoryLocation> InventoryLocations { get; }

    DbSet<StockBalance> StockBalances { get; }

    DbSet<StockTransaction> StockTransactions { get; }

    DbSet<Reservation> Reservations { get; }

    DbSet<Allocation> Allocations { get; }

    DbSet<Dispatch> Dispatches { get; }

    DbSet<Shortage> Shortages { get; }

    DbSet<ProcessedInboxMessage> ProcessedInboxMessages { get; }

    DbSet<IntegrationOutboxMessage> IntegrationOutboxMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}