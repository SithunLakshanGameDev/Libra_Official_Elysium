using Elysium.Resources.Api.Auth;
using Elysium.Resources.Application.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/inventory-locations")]
public sealed class InventoryLocationsController : ControllerBase
{
    private readonly InventoryService _inventory;

    public InventoryLocationsController(InventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
  [ProducesResponseType(typeof(InventoryLocationResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<InventoryLocationResponse>> Create(
        [FromBody] CreateInventoryLocationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.CreateInventoryLocationAsync(request, cancellationToken);
        return Created($"/api/v1/inventory-locations/{result.Id}", result);
    }
}