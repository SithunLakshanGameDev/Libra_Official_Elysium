using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Shelters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/shelters")]
[Authorize] // all endpoints need a valid JWT; writes need a role policy (also re-checked in the service)
[Produces("application/json")]
public class SheltersController(IShelterService service) : ControllerBase
{
    /// <summary>Search/filter shelters (status, availability, facility, accessibility, text, crisis event).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ShelterDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] ShelterQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ShelterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Policies.ManageShelters)]
    [ProducesResponseType(typeof(ShelterDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateShelterRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> UpdateDetails(Guid id, [FromBody] UpdateShelterRequest request, CancellationToken ct) =>
        Ok(await service.UpdateDetailsAsync(id, request, ct));

    [HttpPut("{id:guid}/capacity")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> ChangeCapacity(Guid id, [FromBody] ChangeCapacityRequest request, CancellationToken ct) =>
        Ok(await service.ChangeCapacityAsync(id, request.Capacity, ct));

    [HttpPost("{id:guid}/open")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> Open(Guid id, CancellationToken ct) => Ok(await service.OpenAsync(id, ct));

    [HttpPost("{id:guid}/close")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct) => Ok(await service.CloseAsync(id, ct));

    [HttpPost("{id:guid}/facilities")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> AddFacility(Guid id, [FromBody] FacilityRequest request, CancellationToken ct) =>
        Ok(await service.AddFacilityAsync(id, request, ct));

    [HttpDelete("{id:guid}/facilities/{facilityId:guid}")]
    [Authorize(Policy = Policies.ManageShelters)]
    public async Task<IActionResult> RemoveFacility(Guid id, Guid facilityId, CancellationToken ct) =>
        Ok(await service.RemoveFacilityAsync(id, facilityId, ct));

    /// <summary>Audit trail of important shelter changes.</summary>
    [HttpGet("{id:guid}/history")]
    [Authorize(Policy = Policies.ReviewShelterHistory)]
    [ProducesResponseType(typeof(IReadOnlyList<ShelterChangeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> History(Guid id, CancellationToken ct) => Ok(await service.GetHistoryAsync(id, ct));
}
