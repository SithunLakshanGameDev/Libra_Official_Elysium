using Elysium.Resources.Api.Auth;
using Elysium.Resources.Api.Extensions;
using Elysium.Resources.Application.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/stock-transactions")]
public sealed class StockTransactionsController : ControllerBase
{
    private readonly InventoryService _inventory;

    public StockTransactionsController(InventoryService inventory)
    {
        _inventory = inventory;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    [ProducesResponseType(typeof(StockTransactionResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<StockTransactionResponse>> Create(
        [FromBody] RecordStockTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.GetUserId();
        var result = await _inventory.RecordStockTransactionAsync(request, actorUserId, cancellationToken);
        return Created($"/api/v1/stock-transactions/{result.Id}", result);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] Guid? resourceItemId,
        [FromQuery] Guid? inventoryLocationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _inventory.GetStockTransactionsAsync(
            resourceItemId,
            inventoryLocationId,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }
}