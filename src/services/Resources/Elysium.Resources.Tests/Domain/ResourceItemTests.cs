using Elysium.Resources.Domain.ResourceItems;

namespace Elysium.Resources.Tests.Domain;

public sealed class ResourceItemTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesActiveResource()
    {
        var item = new ResourceItem(
            "med-kit",
            "Medical kit",
            "each",
            "Standard field medical kit.");

        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal("MED-KIT", item.Code);
        Assert.Equal("Medical kit", item.Name);
        Assert.True(item.IsActive);
        Assert.Equal(DateTimeKind.Utc, item.CreatedAtUtc.Kind);
    }

    [Fact]
    public void Constructor_WithEmptyCode_ThrowsException()
    {
        var action = () => new ResourceItem("", "Name", "each", "Desc");

        Assert.Throws<ArgumentException>(action);
    }
}
