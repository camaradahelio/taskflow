using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Repositories;

public interface ITaskRepository
{
    Task<TaskEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<TaskEntity>> GetByProjectIdAsync(
        Guid projectId,
        DomainTaskStatus? status,
        TaskPriority? priority,
        CancellationToken ct = default);

    Task<bool> HasInProgressTasksByProjectIdAsync(Guid projectId, CancellationToken ct = default);

    Task AddAsync(TaskEntity task, CancellationToken ct = default);
    Task UpdateAsync(TaskEntity task, CancellationToken ct = default);
    Task DeleteAsync(TaskEntity task, CancellationToken ct = default);
}
