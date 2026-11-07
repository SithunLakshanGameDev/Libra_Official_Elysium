namespace Elysium.Resources.Domain.Reservations;

public enum ReservationStatus
{
    Pending = 1,
    Confirmed = 2,
    PartiallyAllocated = 3,
    FullyAllocated = 4,
    Released = 5,
    Cancelled = 6,
    Expired = 7
}
