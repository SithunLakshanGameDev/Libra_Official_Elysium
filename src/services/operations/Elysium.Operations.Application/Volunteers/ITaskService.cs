using Elysium.Operations.Application.Shelters;

namespace Elysium.Operations.Application.Volunteers;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken ct = default);
    Task<TaskDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<TaskDto>> SearchAsync(TaskQuery query, CancellationToken ct = default);
    Task<TaskDto> AssignAsync(Guid taskId, Guid volunteerId, CancellationToken ct = default);
    Task<TaskDto> CancelAsync(Guid taskId, CancellationToken ct = default);
    Task<AssignmentDto> AcceptAsync(Guid assignmentId, CancellationToken ct = default);
    Task<AssignmentDto> DeclineAsync(Guid assignmentId, string reason, CancellationToken ct = default);
    Task<AssignmentDto> CompleteAsync(Guid assignmentId, CompleteTaskRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<MyAssignmentDto>> GetMyAssignmentsAsync(CancellationToken ct = default);
}
