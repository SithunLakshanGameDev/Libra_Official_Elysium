using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/assignments")]
[Authorize]
[Produces("application/json")]
public class AssignmentsController(ITaskService legacyTasks, IOpportunityService opportunities) : ControllerBase
{
    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct) => Ok(await legacyTasks.AcceptAsync(id, ct));

    [HttpPost("{id:guid}/decline")]
    public async Task<IActionResult> Decline(Guid id, [FromBody] ReasonRequest request, CancellationToken ct) =>
        Ok(await legacyTasks.DeclineAsync(id, request.Reason, ct));

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteTaskRequest request, CancellationToken ct) =>
        Ok(await legacyTasks.CompleteAsync(id, request, ct));

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAssignmentRequest request, CancellationToken ct) =>
        Ok(await opportunities.CancelMyAssignmentAsync(id, request, ct));

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct) =>
        Ok(await opportunities.ConfirmAssignmentAsync(id, ct));

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ReasonRequest request, CancellationToken ct) =>
        Ok(await opportunities.RejectAssignmentAsync(id, request, ct));

    [HttpPost("{id:guid}/request-info")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> RequestInfo(Guid id, [FromBody] RequestInfoRequest request, CancellationToken ct) =>
        Ok(await opportunities.RequestInfoAsync(id, request, ct));

    [HttpPost("{id:guid}/attendance")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Attendance(Guid id, [FromBody] AttendanceRequest request, CancellationToken ct) =>
        Ok(await opportunities.RecordAttendanceAsync(id, request, ct));

    [HttpPost("{id:guid}/complete-coordinator")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> CompleteCoordinator(Guid id, [FromBody] CompleteAssignmentRequest request, CancellationToken ct) =>
        Ok(await opportunities.CompleteAssignmentAsync(id, request, ct));
}