using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Shelters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/shelters/{shelterId:guid}/allocations")]
[Authorize]
[Produces("application/json")]
public class AllocationsController(IAllocationService service) : ControllerBase
{
    /// <summary>Check people in. 409 if the shelter does not have enough space left (e.g. you lost the race for the last place).</summary>
    [HttpPost]
    [Authorize(Policy = Policies.ManageShelterOperations)]
    [ProducesResponseType(typeof(AllocationResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Allocate(Guid shelterId, [FromBody] AllocateRequest request, CancellationToken ct)
    {
        var result = await service.AllocateAsync(shelterId, request, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Check out an allocation and release its places.</summary>
    [HttpPost("{allocationId:guid}/check-out")]
    [Authorize(Policy = Policies.ManageShelterOperations)]
    [ProducesResponseType(typeof(AllocationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CheckOut(Guid shelterId, Guid allocationId, CancellationToken ct) =>
        Ok(await service.CheckOutAsync(shelterId, allocationId, ct));

    /// <summary>Allocation history (who allocated/released, and when).</summary>
    [HttpGet]
    [Authorize(Policy = Policies.ReviewShelterHistory)]
    public async Task<IActionResult> History(Guid shelterId, [FromQuery] AllocationHistoryQuery query, CancellationToken ct) =>
        Ok(await service.GetHistoryAsync(shelterId, query, ct));
}
