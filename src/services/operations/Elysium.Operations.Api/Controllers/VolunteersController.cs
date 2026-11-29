using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/volunteers")]
[Authorize]
[Produces("application/json")]
public class VolunteersController(IVolunteerService service, ITaskService tasks) : ControllerBase
{
    /// <summary>Register the current user's volunteer profile (any authenticated user).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(VolunteerDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterVolunteerRequest request, CancellationToken ct)
    {
        var created = await service.RegisterAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("me/status")]
    [ProducesResponseType(typeof(VolunteerMeStatusDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyStatus(CancellationToken ct) => Ok(await service.GetMyStatusAsync(ct));

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct) => Ok(await service.GetMeAsync(ct));

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateVolunteerRequest request, CancellationToken ct) =>
        Ok(await service.UpdateMeAsync(request, ct));

    [HttpGet("me/assignments")]
    public async Task<IActionResult> MyAssignments(CancellationToken ct) => Ok(await tasks.GetMyAssignmentsAsync(ct));

    /// <summary>Coordinator list (phone numbers are masked).</summary>
    [HttpGet]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Search([FromQuery] VolunteerQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    /// <summary>Verified volunteers available for the whole window, with the skill (if given), and not already committed.</summary>
    [HttpGet("eligible")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Eligible([FromQuery] EligibleVolunteerQuery query, CancellationToken ct) =>
        Ok(await service.FindEligibleAsync(query, ct));

    /// <summary>Full profile - owner or coordinator only.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost("{id:guid}/review")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Review(Guid id, CancellationToken ct) => Ok(await service.ReviewAsync(id, ct));

    [HttpPost("{id:guid}/verify")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken ct) => Ok(await service.VerifyAsync(id, ct));

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ReasonRequest request, CancellationToken ct) =>
        Ok(await service.RejectAsync(id, request.Reason, ct));

    [HttpPost("{id:guid}/suspend")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Suspend(Guid id, [FromBody] ReasonRequest request, CancellationToken ct) =>
        Ok(await service.SuspendAsync(id, request.Reason, ct));

    [HttpPost("{id:guid}/skills")]
    public async Task<IActionResult> AddSkill(Guid id, [FromBody] AddSkillRequest request, CancellationToken ct) =>
        Ok(await service.AddSkillAsync(id, request.SkillId, ct));

    [HttpDelete("{id:guid}/skills/{skillId:guid}")]
    public async Task<IActionResult> RemoveSkill(Guid id, Guid skillId, CancellationToken ct) =>
        Ok(await service.RemoveSkillAsync(id, skillId, ct));

    [HttpPost("{id:guid}/availability")]
    public async Task<IActionResult> AddAvailability(Guid id, [FromBody] AvailabilityRequest request, CancellationToken ct) =>
        Ok(await service.AddAvailabilityAsync(id, request, ct));

    [HttpDelete("{id:guid}/availability/{slotId:guid}")]
    public async Task<IActionResult> RemoveAvailability(Guid id, Guid slotId, CancellationToken ct) =>
        Ok(await service.RemoveAvailabilityAsync(id, slotId, ct));
}
