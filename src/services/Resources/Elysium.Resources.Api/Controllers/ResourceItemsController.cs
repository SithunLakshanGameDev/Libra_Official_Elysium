using Elysium.Resources.Api.Auth;
using Elysium.Resources.Application.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/resource-items")]
public sealed class ResourceItemsController : ControllerBase
{
    private readonly InventoryService _inventory;

    public ResourceItemsController(InventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    [ProducesResponseType(typeof(ResourceItemResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ResourceItemResponse>> Create(
        [FromBody] CreateResourceItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _inventory.CreateResourceItemAsync(request, cancellationToken);
        return Created($"/api/v1/resource-items/{result.Id}", result);
    }
}