using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Projects;

public sealed class CreateProjectUseCase(IProjectRepository projectRepository, TimeProvider timeProvider)
{
    public async Task<Result<ProjectResponse>> ExecuteAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var project = new Project(request.Name, request.Description, now);

        await projectRepository.AddAsync(project, ct);

        return Result<ProjectResponse>.Created(MapToResponse(project));
    }

    private static ProjectResponse MapToResponse(Project project) =>
        new(project.Id, project.Name, project.Description, project.Status, project.CreatedAt);
}
