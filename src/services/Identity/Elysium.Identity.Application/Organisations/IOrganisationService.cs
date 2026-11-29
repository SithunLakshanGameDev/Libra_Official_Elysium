namespace Elysium.Identity.Application.Organisations;

public sealed record OrganisationView(Guid Id, string Name, DateTimeOffset CreatedAtUtc, string Status = "Approved");
public sealed record OrganisationApplicationView(
    Guid Id,
    string Name,
    string Status,
    string ContactEmail,
    string Description,
    string RequestedByUserId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ReviewedAtUtc,
    string? ReviewReason);
public sealed record MembershipView(string UserId, string Role, DateTimeOffset JoinedAtUtc);
public sealed record Page<T>(int PageNumber, int PageSize, int Total, IReadOnlyList<T> Items);
public sealed record OrganisationResult<T>(int Status, T? Value = default, string? Error = null);

public interface IOrganisationService
{
    Task<bool> CanAccessAsync(Guid organisationId, bool manage, CancellationToken ct = default);
    Task<OrganisationResult<OrganisationView>> CreateAsync(string name, string administratorId,
        string reason, Guid correlationId, CancellationToken ct = default);
    Task<OrganisationResult<Page<OrganisationView>>> ListAsync(int page, int pageSize, CancellationToken ct = default);
    Task<OrganisationResult<OrganisationView>> GetAsync(Guid id, CancellationToken ct = default);
    Task<OrganisationResult<Page<MembershipView>>> MembersAsync(Guid id, int page, int pageSize, CancellationToken ct = default);
    Task<OrganisationResult<object>> SetMemberAsync(Guid id, string userId, string role,
        string reason, Guid correlationId, CancellationToken ct = default);
    Task<OrganisationResult<object>> RemoveMemberAsync(Guid id, string userId,
        string reason, Guid correlationId, CancellationToken ct = default);
    Task<OrganisationResult<OrganisationApplicationView>> ApplyAsync(
        string name, string contactEmail, string description, Guid correlationId, CancellationToken ct = default);
    Task<OrganisationResult<Page<OrganisationApplicationView>>> ListApplicationsAsync(
        int page, int pageSize, CancellationToken ct = default);
    Task<OrganisationResult<OrganisationApplicationView>> ReviewApplicationAsync(
        Guid id, bool approve, string reason, Guid correlationId, CancellationToken ct = default);
}
