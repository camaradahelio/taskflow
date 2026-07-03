using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Projects;

public sealed class GetProjectByIdUseCase(IProjectRepository projectRepository)
{
    public async Task<Result<ProjectResponse>> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var project = await projectRepository.GetByIdAsync(id, ct);

        if (project is null)
            return Result<ProjectResponse>.NotFound($"Projeto com Id '{id}' não encontrado.");

        return Result<ProjectResponse>.Success(
            new(project.Id, project.Name, project.Description, project.Status, project.CreatedAt));
    }
}
