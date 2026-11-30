using Elysium.Operations.Application.Shelters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/public/shelters")]
[AllowAnonymous]
[Produces("application/json")]
public class PublicSheltersController(IShelterService service) : ControllerBase
{
    /// <summary>Public shelter directory (no authentication required).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicShelterDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] PublicShelterQuery query, CancellationToken ct) =>
        Ok(await service.ListPublicAsync(query, ct));
}