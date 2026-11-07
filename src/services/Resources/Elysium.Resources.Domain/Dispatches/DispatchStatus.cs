namespace Elysium.Resources.Domain.Dispatches;

public enum DispatchStatus
{
    Scheduled = 1,
    InTransit = 2,
    Delivered = 3,
    Failed = 4,
    Cancelled = 5
}
