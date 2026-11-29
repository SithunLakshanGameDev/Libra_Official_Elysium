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

    /// <summary>Shelters where the current user has an active shelter-administrator assignment.</summary>
    [HttpGet("mine")]
    [Authorize(Policy = Policies.ManageShelterOperations)]
    [ProducesResponseType(typeof(PagedResult<ShelterDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListMine([FromQuery] ShelterQuery query, CancellationToken ct) =>
        Ok(await service.ListMineAsync(query, ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ShelterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Policies.ManageShelterCatalog)]
    [ProducesResponseType(typeof(ShelterDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateShelterRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.ManageShelterCatalog)]
    public async Task<IActionResult> UpdateDetails(Guid id, [FromBody] UpdateShelterRequest request, CancellationToken ct) =>
        Ok(await service.UpdateDetailsAsync(id, request, ct));

    [HttpPut("{id:guid}/capacity")]
    [Authorize(Policy = Policies.ManageShelterCatalog)]
    public async Task<IActionResult> ChangeCapacity(Guid id, [FromBody] ChangeCapacityRequest request, CancellationToken ct) =>
        Ok(await service.ChangeCapacityAsync(id, request.Capacity, ct));

    [HttpPost("{id:guid}/open")]
    [Authorize(Policy = Policies.ManageShelterOperations)]
    public async Task<IActionResult> Open(Guid id, CancellationToken ct) => Ok(await service.OpenAsync(id, ct));

    [HttpPost("{id:guid}/close")]
    [Authorize(Policy = Policies.ManageShelterOperations)]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct) => Ok(await service.CloseAsync(id, ct));

    [HttpPost("{id:guid}/facilities")]
    [Authorize(Policy = Policies.ManageShelterCatalog)]
    public async Task<IActionResult> AddFacility(Guid id, [FromBody] FacilityRequest request, CancellationToken ct) =>
        Ok(await service.AddFacilityAsync(id, request, ct));

    [HttpDelete("{id:guid}/facilities/{facilityId:guid}")]
    [Authorize(Policy = Policies.ManageShelterCatalog)]
    public async Task<IActionResult> RemoveFacility(Guid id, Guid facilityId, CancellationToken ct) =>
        Ok(await service.RemoveFacilityAsync(id, facilityId, ct));

    [HttpGet("{id:guid}/administrators")]
    [Authorize]
    public async Task<IActionResult> ListAdministrators(Guid id, CancellationToken ct) =>
        Ok(await service.ListAdministratorsAsync(id, ct));

    [HttpPost("{id:guid}/administrators")]
    [Authorize(Policy = Policies.ManageShelterAdministrators)]
    [ProducesResponseType(typeof(ShelterAdministratorDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AssignAdministrator(Guid id, [FromBody] AssignShelterAdministratorRequest request, CancellationToken ct)
    {
        var result = await service.AssignAdministratorAsync(id, request.UserId, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpDelete("{id:guid}/administrators/{userId:guid}")]
    [Authorize(Policy = Policies.ManageShelterAdministrators)]
    public async Task<IActionResult> RemoveAdministrator(Guid id, Guid userId, CancellationToken ct) =>
        Ok(await service.RemoveAdministratorAsync(id, userId, ct));

    /// <summary>Audit trail of important shelter changes.</summary>
    [HttpGet("{id:guid}/history")]
    [Authorize(Policy = Policies.ReviewShelterHistory)]
    [ProducesResponseType(typeof(IReadOnlyList<ShelterChangeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> History(Guid id, CancellationToken ct) => Ok(await service.GetHistoryAsync(id, ct));
}