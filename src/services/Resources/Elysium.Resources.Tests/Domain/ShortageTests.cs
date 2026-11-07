using Elysium.Resources.Domain.Shortages;

namespace Elysium.Resources.Tests.Domain;

public sealed class ShortageTests
{
    [Fact]
    public void Constructor_WhenRequestedExceedsAvailable_CreatesOpenShortage()
    {
        var shortage = new Shortage(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            requestedQuantity: 100,
            availableQuantity: 40,
            notes: "Insufficient stock for crisis response.");

        Assert.NotEqual(Guid.Empty, shortage.Id);
        Assert.Equal(100, shortage.RequestedQuantity);
        Assert.Equal(40, shortage.AvailableQuantity);
        Assert.Equal(ShortageStatus.Open, shortage.Status);
    }

    [Fact]
    public void Constructor_WhenNoShortageExists_ThrowsException()
    {
        var action = () => new Shortage(
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            requestedQuantity: 10,
            availableQuantity: 10);

        Assert.Throws<ArgumentException>(action);
    }
}
