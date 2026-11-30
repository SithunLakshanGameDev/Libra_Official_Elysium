using Elysium.Operations.Application.Shelters;

namespace Elysium.Operations.Application.Volunteers;

public interface ISkillService
{
    Task<IReadOnlyList<SkillDto>> ListAsync(CancellationToken ct = default);
    Task<SkillDto> CreateAsync(CreateSkillRequest request, CancellationToken ct = default);
}

public interface IVolunteerService
{
    Task<VolunteerDto> RegisterAsync(RegisterVolunteerRequest request, CancellationToken ct = default);
    Task<VolunteerMeStatusDto> GetMyStatusAsync(CancellationToken ct = default);
    Task<VolunteerDto> GetMeAsync(CancellationToken ct = default);
    Task<VolunteerDto> UpdateMeAsync(UpdateVolunteerRequest request, CancellationToken ct = default);
    Task<VolunteerDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<VolunteerSummaryDto>> SearchAsync(VolunteerQuery query, CancellationToken ct = default);
    Task<PagedResult<EligibleVolunteerDto>> FindEligibleAsync(EligibleVolunteerQuery query, CancellationToken ct = default);
    Task<VolunteerDto> ReviewAsync(Guid id, CancellationToken ct = default);
    Task<VolunteerDto> VerifyAsync(Guid id, CancellationToken ct = default);
    Task<VolunteerDto> RejectAsync(Guid id, string reason, CancellationToken ct = default);
    Task<VolunteerDto> SuspendAsync(Guid id, string reason, CancellationToken ct = default);
    Task<VolunteerDto> AddSkillAsync(Guid id, Guid skillId, CancellationToken ct = default);
    Task<VolunteerDto> RemoveSkillAsync(Guid id, Guid skillId, CancellationToken ct = default);
    Task<VolunteerDto> AddAvailabilityAsync(Guid id, AvailabilityRequest request, CancellationToken ct = default);
    Task<VolunteerDto> RemoveAvailabilityAsync(Guid id, Guid slotId, CancellationToken ct = default);
}