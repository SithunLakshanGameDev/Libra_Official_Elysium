namespace Elysium.Resources.Contracts.Events;

public sealed class ResourceAllocatedPayload
{
    public Guid AssistanceRequestId { get; init; }

    public Guid ResourceItemId { get; init; }

    public Guid ReservationId { get; init; }

    public Guid AllocationId { get; init; }

    public decimal Quantity { get; init; }

    public bool Succeeded { get; init; }

    public string? FailureReason { get; init; }

    public Guid? ShortageId { get; init; }
}