using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public sealed class TaskRepository(TaskFlowDbContext dbContext) : ITaskRepository
{
    public async Task<TaskEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<TaskEntity>> GetByProjectIdAsync(
        Guid projectId,
        DomainTaskStatus? status,
        TaskPriority? priority,
        CancellationToken ct = default)
    {
        var query = dbContext.Tasks
            .Where(t => t.ProjectId == projectId)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        return await query
            .OrderBy(t => t.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<bool> HasInProgressTasksByProjectIdAsync(Guid projectId, CancellationToken ct = default)
        => await dbContext.Tasks.AnyAsync(
            t => t.ProjectId == projectId && t.Status == DomainTaskStatus.InProgress, ct);

    public async Task AddAsync(TaskEntity task, CancellationToken ct = default)
    {
        await dbContext.Tasks.AddAsync(task, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TaskEntity task, CancellationToken ct = default)
    {
        dbContext.Tasks.Update(task);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(TaskEntity task, CancellationToken ct = default)
    {
        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync(ct);
    }
}
