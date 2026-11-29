using Elysium.Assistance.Domain.OperationalAreas;

namespace Elysium.Assistance.Tests.Domain;

public sealed class OperationalAreaGeographyTests
{
    [Theory]
    [InlineData(-91, 0, 500)]
    [InlineData(91, 0, 500)]
    [InlineData(0, -181, 500)]
    [InlineData(0, 181, 500)]
    [InlineData(0, 0, 49)]
    [InlineData(0, 0, 200_001)]
    public void InvalidCoordinatesOrRadius_Throw(
        decimal latitude,
        decimal longitude,
        int radiusMetres)
    {
        Assert.ThrowsAny<ArgumentOutOfRangeException>(() =>
            OperationalArea.ValidateGeography(
                latitude,
                longitude,
                radiusMetres));
    }

    [Fact]
    public void ValidCoordinatesAndRadius_Succeed()
    {
        var exception = Record.Exception(() =>
            OperationalArea.ValidateGeography(10, 100, 500));

        Assert.Null(exception);
    }
}