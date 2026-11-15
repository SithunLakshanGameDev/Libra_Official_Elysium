using Elysium.Resources.Api.Auth;
using Elysium.Resources.Api.Extensions;
using Elysium.Resources.Application.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/dispatches")]
public sealed class DispatchesController : ControllerBase
{
    private readonly ReservationWorkflowService _workflow;

    public DispatchesController(ReservationWorkflowService workflow)
    {
        _workflow = workflow;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<DispatchResponse>> Create(
        [FromBody] CreateDispatchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _workflow.CreateDispatchAsync(
            request,
            User.GetUserId(),
            cancellationToken);

        return Created($"/api/v1/dispatches/{result.Id}", result);
    }
}