using Elysium.Resources.Api.Auth;
using Elysium.Resources.Application.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Resources.Api.Controllers;

[ApiController]
[Route("api/v1/reservations")]
public sealed class ReservationsController : ControllerBase
{
    private readonly ReservationWorkflowService _workflow;

    public ReservationsController(ReservationWorkflowService workflow)
    {
        _workflow = workflow;
    }

    [HttpPost]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<ReservationResponse>> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _workflow.CreateReservationAsync(request, cancellationToken);
        return Created($"/api/v1/reservations/{result.Id}", result);
    }

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<ReservationResponse>> Confirm(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _workflow.ConfirmReservationAsync(id, cancellationToken));
    }

    [HttpPost("{id:guid}/release")]
    [Authorize(Policy = ResourcesAuth.WritePolicy)]
    public async Task<ActionResult<ReservationResponse>> Release(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _workflow.ReleaseReservationAsync(id, cancellationToken));
    }
}