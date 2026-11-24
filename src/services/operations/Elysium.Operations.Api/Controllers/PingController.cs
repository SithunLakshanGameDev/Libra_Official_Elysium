using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/operations")]
public class PingController : ControllerBase
{
    /// <summary>Simple liveness endpoint so Swagger lists something on day one.</summary>
    [HttpGet("ping")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult Ping() => Ok(new { service = "operations", status = "ok", utc = DateTime.UtcNow });
}
