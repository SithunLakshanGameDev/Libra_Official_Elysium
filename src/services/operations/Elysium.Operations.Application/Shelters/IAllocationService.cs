namespace Elysium.Operations.Application.Shelters;

public interface IAllocationService
{
    Task<AllocationResult> AllocateAsync(Guid shelterId, AllocateRequest request, CancellationToken ct = default);
    Task<AllocationResult> CheckOutAsync(Guid shelterId, Guid allocationId, CancellationToken ct = default);
    Task<PagedResult<AllocationDto>> GetHistoryAsync(Guid shelterId, AllocationHistoryQuery query, CancellationToken ct = default);
}
