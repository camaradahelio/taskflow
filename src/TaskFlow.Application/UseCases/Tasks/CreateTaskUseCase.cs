using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Tasks;

public sealed class CreateTaskUseCase(IProjectRepository projectRepository, ITaskRepository taskRepository, TimeProvider timeProvider)
{
    public async Task<Result<TaskResponse>> ExecuteAsync(Guid projectId, CreateTaskRequest request, CancellationToken ct = default)
    {
        var project = await projectRepository.GetByIdAsync(projectId, ct);

        if (project is null)
            return Result<TaskResponse>.NotFound($"Projeto com Id '{projectId}' não encontrado.");

        // Regra de negócio: não é permitido criar tarefas em projetos arquivados
        if (project.Status is ProjectStatus.Archived)
            return Result<TaskResponse>.UnprocessableEntity(
                "Não é possível criar tarefas em um projeto com status 'Archived'.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var task = new TaskEntity(request.Title, request.Priority, projectId, now, request.Description);

        await taskRepository.AddAsync(task, ct);

        return Result<TaskResponse>.Created(MapToResponse(task));
    }

    private static TaskResponse MapToResponse(TaskEntity task) =>
        new(task.Id, task.Title, task.Description, task.Status, task.Priority, task.CreatedAt, task.CompletedAt, task.ProjectId);
}
