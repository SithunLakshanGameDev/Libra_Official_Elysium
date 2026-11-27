using System.ComponentModel.DataAnnotations;
using Elysium.Operations.Domain.Shelters;

namespace Elysium.Operations.Application.Shelters;

public record AllocateRequest([Range(1, 100000)] int People, Guid? AssistanceRequestId);

public record AllocationDto(
    Guid Id, Guid ShelterId, int People, Guid? AssistanceRequestId, string Status,
    Guid AllocatedByUserId, DateTime AllocatedAtUtc, Guid? ReleasedByUserId, DateTime? ReleasedAtUtc);

public record AllocationResult(AllocationDto Allocation, int Occupancy, int Capacity, int AvailableSpaces);

public class AllocationHistoryQuery
{
    public AllocationStatus? Status { get; set; }
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 20;
}
