using Elysium.Identity.Api.Authorization;
using Elysium.Identity.Api.Middleware;
using Elysium.Identity.Application.Authorization;
using Elysium.Identity.Application.Organisations;
using Elysium.Identity.Contracts.Organisations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elysium.Identity.Api.Controllers;

[ApiController, Route("api/v1/organisations"), Authorize]
[ProducesResponseType(typeof(ProblemDetails), 401)]
[ProducesResponseType(typeof(ProblemDetails), 403)]
[ProducesResponseType(typeof(ProblemDetails), 404)]
[ProducesResponseType(typeof(ProblemDetails), 409)]
[ProducesResponseType(typeof(ValidationProblemDetails), 400)]
public sealed class OrganisationsController(IOrganisationService service) : ControllerBase
{
    private Guid CorrelationId => (Guid)HttpContext.Items[CorrelationIdMiddleware.ItemKey]!;

    [HttpPost, Authorize(Roles = IdentityRoles.SystemAdministrator)]
    [ProducesResponseType(typeof(OrganisationView), 201)]
    public async Task<IActionResult> Create(CreateOrganisationRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request.Name, request.AdministratorUserId,
            request.Reason, CorrelationId, ct);
        return result.Status == 201 ? CreatedAtAction(nameof(Get),
            new { organisationId = result.Value!.Id }, result.Value) : Respond(result);
    }

    [HttpGet, ProducesResponseType(typeof(Page<OrganisationView>), 200)]
    public async Task<IActionResult> List(CancellationToken ct, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) => Respond(await service.ListAsync(page, pageSize, ct));

    [HttpGet("{organisationId:guid}"), Authorize(Policy = OrganisationPolicies.Read)]
    [ProducesResponseType(typeof(OrganisationView), 200)]
    public async Task<IActionResult> Get(Guid organisationId, CancellationToken ct) =>
        Respond(await service.GetAsync(organisationId, ct));

    [HttpGet("{organisationId:guid}/memberships"), Authorize(Policy = OrganisationPolicies.Read)]
    [ProducesResponseType(typeof(Page<MembershipView>), 200)]
    public async Task<IActionResult> Members(Guid organisationId, CancellationToken ct,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Respond(await service.MembersAsync(organisationId, page, pageSize, ct));

    [HttpPut("{organisationId:guid}/memberships/{userId}"), Authorize(Policy = OrganisationPolicies.Manage)]
    [ProducesResponseType(204)]
    public async Task<IActionResult> SetMember(Guid organisationId, string userId,
        SetMembershipRequest request, CancellationToken ct) => Respond(await service.SetMemberAsync(
            organisationId, userId, request.Role, request.Reason, CorrelationId, ct));

    [HttpDelete("{organisationId:guid}/memberships/{userId}"), Authorize(Policy = OrganisationPolicies.Manage)]
    [ProducesResponseType(204)]
    public async Task<IActionResult> RemoveMember(Guid organisationId, string userId,
        [FromBody] RemoveMembershipRequest request, CancellationToken ct) => Respond(await service.RemoveMemberAsync(
            organisationId, userId, request.Reason, CorrelationId, ct));

    [HttpPost("applications")]
    [ProducesResponseType(typeof(OrganisationApplicationView), 201)]
    public async Task<IActionResult> Apply(
        [FromBody] ApplyOrganisationRequest request,
        CancellationToken ct)
    {
        var result = await service.ApplyAsync(
            request.Name, request.ContactEmail, request.Description, CorrelationId, ct);
        return result.Status == 201
            ? CreatedAtAction(nameof(Get), new { organisationId = result.Value!.Id }, result.Value)
            : Respond(result);
    }

    [HttpGet("applications")]
    [Authorize(Roles = $"{IdentityRoles.PartnerOfficer},{IdentityRoles.SystemAdministrator}")]
    [ProducesResponseType(typeof(Page<OrganisationApplicationView>), 200)]
    public async Task<IActionResult> ListApplications(
        CancellationToken ct,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Respond(await service.ListApplicationsAsync(page, pageSize, ct));

    [HttpPatch("applications/{organisationId:guid}")]
    [Authorize(Roles = $"{IdentityRoles.PartnerOfficer},{IdentityRoles.SystemAdministrator}")]
    [ProducesResponseType(typeof(OrganisationApplicationView), 200)]
    public async Task<IActionResult> ReviewApplication(
        Guid organisationId,
        [FromBody] ReviewOrganisationApplicationRequest request,
        CancellationToken ct) =>
        Respond(await service.ReviewApplicationAsync(
            organisationId, request.Approve, request.Reason, CorrelationId, ct));

    private IActionResult Respond<T>(OrganisationResult<T> result)
    {
        if (result.Status == 204) return NoContent();
        if (result.Status == 200) return Ok(result.Value);
        var problem = new ProblemDetails { Status = result.Status, Instance = Request.Path,
            Title = result.Status switch { 400 => "Invalid request.", 401 => "Authentication is required.",
                403 => "You do not have permission.", 404 => "Organisation not found.", _ => "The operation conflicts with current state." },
            Detail = result.Error };
        problem.Extensions["correlationId"] = CorrelationId.ToString();
        return new ObjectResult(problem) { StatusCode = result.Status, ContentTypes = { "application/problem+json" } };
    }
}
