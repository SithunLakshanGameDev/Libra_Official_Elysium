using Elysium.Resources.Api.Auth;
using Elysium.Resources.Api.Extensions;
using Elysium.Resources.Application.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/allocations")]
public sealed class AllocationsController : ControllerBase
{
    private readonly ReservationWorkflowService _workflow;

    public AllocationsController(ReservationWorkflowService workflow)
    {
        _workflow = workflow;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<AllocationResponse>> Create(
        [FromBody] CreateAllocationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _workflow.CreateAllocationAsync(
            request,
            User.GetUserId(),
            cancellationToken);

        return Created($"/api/v1/allocations/{result.Id}", result);
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<AllocationResponse>> Approve(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _workflow.ApproveAllocationAsync(id, cancellationToken));
    }
}