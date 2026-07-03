using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Projects;

public sealed class UpdateProjectUseCase(IProjectRepository projectRepository, ITaskRepository taskRepository)
{
    public async Task<Result> ExecuteAsync(Guid id, UpdateProjectRequest request, CancellationToken ct = default)
    {
        var project = await projectRepository.GetByIdAsync(id, ct);

        if (project is null)
            return Result.NotFound($"Projeto com Id '{id}' não encontrado.");

        // Regra de negócio: só permite arquivar se não houver tarefas em andamento
        if (request.Status is ProjectStatus.Archived)
        {
            var hasInProgress = await taskRepository.HasInProgressTasksByProjectIdAsync(id, ct);
            if (hasInProgress)
                return Result.UnprocessableEntity(
                    "Não é possível arquivar o projeto pois existem tarefas com status 'InProgress'. " +
                    "Conclua ou remova as tarefas em andamento antes de arquivar o projeto.");
        }

        project.Update(request.Name, request.Description, request.Status);
        await projectRepository.UpdateAsync(project, ct);

        return Result.Success();
    }
}
