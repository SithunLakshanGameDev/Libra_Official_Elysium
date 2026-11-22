using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/skills")]
[Authorize]
[Produces("application/json")]
public class SkillsController(ISkillService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost]
    [Authorize(Policy = Policies.ManageVolunteers)]
    [ProducesResponseType(typeof(SkillDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateSkillRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await service.CreateAsync(request, ct));
}
