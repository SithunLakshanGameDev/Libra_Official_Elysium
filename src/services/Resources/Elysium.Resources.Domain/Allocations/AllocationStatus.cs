namespace Elysium.Resources.Domain.Allocations;

public enum AllocationStatus
{
    Proposed = 1,
    Approved = 2,
    PartiallyDispatched = 3,
    Dispatched = 4,
    Cancelled = 5
}
