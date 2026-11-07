using Elysium.Resources.Domain.Reservations;

namespace Elysium.Resources.Tests.Domain;

public sealed class ReservationTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesPendingReservation()
    {
        var reservation = new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            25);

        Assert.NotEqual(Guid.Empty, reservation.Id);
        Assert.Equal(25, reservation.Quantity);
        Assert.Equal(ReservationStatus.Pending, reservation.Status);
        Assert.Equal(DateTimeKind.Utc, reservation.CreatedAtUtc.Kind);
    }

    [Fact]
    public void Constructor_WithNonPositiveQuantity_ThrowsException()
    {
        var action = () => new Reservation(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            0);

        Assert.Throws<ArgumentOutOfRangeException>(action);
    }
}
