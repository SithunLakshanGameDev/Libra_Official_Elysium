namespace Elysium.Resources.Domain.Allocations;

public sealed class Allocation
{
    private Allocation()
    {
    }

    public Allocation(
        Guid reservationId,
        Guid assistanceRequestId,
        decimal quantity,
        Guid allocatedByUserId)
    {
        if (reservationId == Guid.Empty)
        {
            throw new ArgumentException("Reservation ID is required.", nameof(reservationId));
        }

        if (assistanceRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assistance request ID is required.",
                nameof(assistanceRequestId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Allocated quantity must be greater than zero.");
        }

        if (allocatedByUserId == Guid.Empty)
        {
            throw new ArgumentException(
                "Allocator user ID is required.",
                nameof(allocatedByUserId));
        }

        Id = Guid.NewGuid();
        ReservationId = reservationId;
        AssistanceRequestId = assistanceRequestId;
        Quantity = quantity;
        Status = AllocationStatus.Proposed;
        AllocatedByUserId = allocatedByUserId;
        AllocatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = AllocatedAtUtc;
        RowVersion = new byte[8];
    }

    public Guid Id { get; private set; }

    public Guid ReservationId { get; private set; }

    public Guid AssistanceRequestId { get; private set; }

    public decimal Quantity { get; private set; }

    public AllocationStatus Status { get; private set; }

    public Guid AllocatedByUserId { get; private set; }

    public DateTime AllocatedAtUtc { get; private set; }

    public DateTime UpdatedAtUtc { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public void Approve()
    {
        if (Status != AllocationStatus.Proposed)
        {
            throw new InvalidOperationException("Only proposed allocations can be approved.");
        }

        Status = AllocationStatus.Approved;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkDispatched()
    {
        if (Status != AllocationStatus.Approved)
        {
            throw new InvalidOperationException("Only approved allocations can be dispatched.");
        }

        Status = AllocationStatus.Dispatched;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}