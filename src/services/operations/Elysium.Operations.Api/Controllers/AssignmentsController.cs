using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/assignments")]
[Authorize] // the service checks that the caller is the assigned volunteer (or a coordinator for completion)
[Produces("application/json")]
public class AssignmentsController(ITaskService service) : ControllerBase
{
    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct) => Ok(await service.AcceptAsync(id, ct));

    [HttpPost("{id:guid}/decline")]
    public async Task<IActionResult> Decline(Guid id, [FromBody] ReasonRequest request, CancellationToken ct) =>
        Ok(await service.DeclineAsync(id, request.Reason, ct));

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteTaskRequest request, CancellationToken ct) =>
        Ok(await service.CompleteAsync(id, request, ct));
}
