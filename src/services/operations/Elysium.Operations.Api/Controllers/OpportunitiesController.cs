using Elysium.Operations.Api.Infrastructure;
using Elysium.Operations.Application.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Operations.Api.Controllers;

[ApiController]
[Route("api/opportunities")]
[Authorize]
[Produces("application/json")]
public class OpportunitiesController(IOpportunityService opportunities, ITaskService assignments) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] OpportunityQuery query, CancellationToken ct) =>
        Ok(await opportunities.SearchAsync(query, ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await opportunities.GetAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Create([FromBody] UpsertOpportunityRequest request, CancellationToken ct)
    {
        var created = await opportunities.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertOpportunityRequest request, CancellationToken ct) =>
        Ok(await opportunities.UpdateAsync(id, request, ct));

    [HttpPost("{id:guid}/submit-review")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> SubmitForReview(Guid id, CancellationToken ct) =>
        Ok(await opportunities.SubmitForReviewAsync(id, ct));

    [HttpPost("{id:guid}/publish")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken ct) =>
        Ok(await opportunities.PublishAsync(id, ct));

    [HttpPost("{id:guid}/close")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct) =>
        Ok(await opportunities.CloseAsync(id, ct));

    [HttpPost("{id:guid}/archive")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct) =>
        Ok(await opportunities.ArchiveAsync(id, ct));

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct) =>
        Ok(await opportunities.AcceptAsync(id, ct));

    [HttpGet("{id:guid}/assignments")]
    [Authorize(Policy = Policies.ManageVolunteers)]
    public async Task<IActionResult> ListAssignments(Guid id, [FromQuery] OpportunityAssignmentQuery query, CancellationToken ct) =>
        Ok(await opportunities.ListAssignmentsForOpportunityAsync(id, query, ct));

    [HttpGet("assignments/me")]
    public async Task<IActionResult> MyAssignments(CancellationToken ct) => Ok(await assignments.GetMyAssignmentsAsync(ct));
}