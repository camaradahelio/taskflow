using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Projects;

public sealed class GetAllProjectsUseCase(IProjectRepository projectRepository)
{
    public async Task<Result<IReadOnlyList<ProjectResponse>>> ExecuteAsync(ProjectStatus? status, CancellationToken ct = default)
    {
        var projects = await projectRepository.GetAllAsync(status, ct);

        var response = projects
            .Select(p => new ProjectResponse(p.Id, p.Name, p.Description, p.Status, p.CreatedAt))
            .ToList()
            .AsReadOnly();

        return Result<IReadOnlyList<ProjectResponse>>.Success(response);
    }
}
