using Elysium.Resources.Application.Abstractions;
using Elysium.Resources.Domain.Allocations;
using Elysium.Resources.Domain.Dispatches;
using Elysium.Resources.Domain.Integration;
using Elysium.Resources.Domain.InventoryLocations;
using Elysium.Resources.Domain.Reservations;
using Elysium.Resources.Domain.ResourceItems;
using Elysium.Resources.Domain.Shortages;
using Elysium.Resources.Domain.StockBalances;
using Elysium.Resources.Domain.StockTransactions;
using Microsoft.EntityFrameworkCore;

namespace Elysium.Resources.Infrastructure.Persistence;

public sealed class ResourcesDbContext : DbContext, IResourcesDbContext
{
    public ResourcesDbContext(DbContextOptions<ResourcesDbContext> options)
        : base(options)
    {
    }

    public DbSet<ResourceItem> ResourceItems => Set<ResourceItem>();

    public DbSet<InventoryLocation> InventoryLocations => Set<InventoryLocation>();

    public DbSet<StockBalance> StockBalances => Set<StockBalance>();

    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<Allocation> Allocations => Set<Allocation>();

    public DbSet<Dispatch> Dispatches => Set<Dispatch>();

    public DbSet<Shortage> Shortages => Set<Shortage>();

    public DbSet<ProcessedInboxMessage> ProcessedInboxMessages => Set<ProcessedInboxMessage>();

    public DbSet<IntegrationOutboxMessage> IntegrationOutboxMessages => Set<IntegrationOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ResourcesDbContext).Assembly);
    }
}