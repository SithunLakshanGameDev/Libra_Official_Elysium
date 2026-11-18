using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize(Policy = Policies.ManageVolunteers)]
[Produces("application/json")]
public class TasksController(ITaskService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] TaskQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    /// <summary>Assign a verified, available, skilled volunteer. Publishes VolunteerAssigned.</summary>
    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignVolunteerRequest request, CancellationToken ct) =>
        Ok(await service.AssignAsync(id, request.VolunteerId, ct));

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct) => Ok(await service.CancelAsync(id, ct));
}
