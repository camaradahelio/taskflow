using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Tasks;

public sealed class GetTasksByProjectUseCase(IProjectRepository projectRepository, ITaskRepository taskRepository)
{
    public async Task<Result<IReadOnlyList<TaskResponse>>> ExecuteAsync(
        Guid projectId,
        DomainTaskStatus? status,
        TaskPriority? priority,
        CancellationToken ct = default)
    {
        var project = await projectRepository.GetByIdAsync(projectId, ct);

        if (project is null)
            return Result<IReadOnlyList<TaskResponse>>.NotFound($"Projeto com Id '{projectId}' não encontrado.");

        var tasks = await taskRepository.GetByProjectIdAsync(projectId, status, priority, ct);

        var response = tasks
            .Select(t => new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.Priority, t.CreatedAt, t.CompletedAt, t.ProjectId))
            .ToList()
            .AsReadOnly();

        return Result<IReadOnlyList<TaskResponse>>.Success(response);
    }
}
