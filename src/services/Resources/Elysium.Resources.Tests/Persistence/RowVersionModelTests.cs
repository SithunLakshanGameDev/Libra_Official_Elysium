using Elysium.Resources.Domain.Allocations;
using Elysium.Resources.Domain.Dispatches;
using Elysium.Resources.Domain.InventoryLocations;
using Elysium.Resources.Domain.Reservations;
using Elysium.Resources.Domain.ResourceItems;
using Elysium.Resources.Domain.Shortages;
using Elysium.Resources.Domain.StockBalances;
using Elysium.Resources.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Elysium.Resources.Tests.Persistence;

public sealed class RowVersionModelTests
{
    [Theory]
    [InlineData(typeof(ResourceItem))]
    [InlineData(typeof(InventoryLocation))]
    [InlineData(typeof(Reservation))]
    [InlineData(typeof(Allocation))]
    [InlineData(typeof(Dispatch))]
    [InlineData(typeof(Shortage))]
    [InlineData(typeof(StockBalance))]
    public void RowVersion_IsConfiguredAsConcurrencyToken(Type entityType)
    {
        var model = CreateModel();

        var entity = model.FindEntityType(entityType)
            ?? throw new InvalidOperationException($"Entity type {entityType.Name} was not found.");

        var rowVersion = entity.FindProperty(nameof(ResourceItem.RowVersion))
            ?? throw new InvalidOperationException("RowVersion property was not found.");

        Assert.True(rowVersion.IsConcurrencyToken);
    }

    private static IModel CreateModel()
    {
        var options = new DbContextOptionsBuilder<ResourcesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ResourcesDbContext(options);
        return context.Model;
    }
}
