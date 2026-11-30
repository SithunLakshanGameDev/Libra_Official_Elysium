namespace Elysium.Operations.Application.Shelters;

public interface IShelterService
{
    Task<ShelterDto> CreateAsync(CreateShelterRequest request, CancellationToken ct = default);
    Task<ShelterDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<PublicShelterDto>> ListPublicAsync(PublicShelterQuery query, CancellationToken ct = default);
    Task<PagedResult<ShelterDto>> SearchAsync(ShelterQuery query, CancellationToken ct = default);
    Task<ShelterDto> UpdateDetailsAsync(Guid id, UpdateShelterRequest request, CancellationToken ct = default);
    Task<ShelterDto> ChangeCapacityAsync(Guid id, int capacity, CancellationToken ct = default);
    Task<ShelterDto> OpenAsync(Guid id, CancellationToken ct = default);
    Task<ShelterDto> CloseAsync(Guid id, CancellationToken ct = default);
    Task<ShelterDto> CheckInAsync(Guid id, int people, CancellationToken ct = default);
    Task<ShelterDto> CheckOutAsync(Guid id, int people, CancellationToken ct = default);
    Task<ShelterDto> AddFacilityAsync(Guid id, FacilityRequest request, CancellationToken ct = default);
    Task<ShelterDto> RemoveFacilityAsync(Guid id, Guid facilityId, CancellationToken ct = default);
    Task<IReadOnlyList<ShelterChangeDto>> GetHistoryAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<ShelterDto>> ListMineAsync(ShelterQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<ShelterAdministratorDto>> ListAdministratorsAsync(Guid shelterId, CancellationToken ct = default);
    Task<ShelterAdministratorDto> AssignAdministratorAsync(Guid shelterId, Guid userId, CancellationToken ct = default);
    Task<ShelterAdministratorDto> RemoveAdministratorAsync(Guid shelterId, Guid userId, CancellationToken ct = default);
}
