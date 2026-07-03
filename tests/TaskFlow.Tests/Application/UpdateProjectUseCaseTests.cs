using Moq;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases.Projects;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Tests.Application;

public class UpdateProjectUseCaseTests
{
    private readonly Mock<IProjectRepository> _projectRepoMock = new();
    private readonly Mock<ITaskRepository> _taskRepoMock = new();

    [Fact]
    public async Task UpdateProjectUseCase_Archive_ShouldReturn422_WhenProjectHasInProgressTasks()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var project = new Project("Meu Projeto", null, DateTime.UtcNow);
        var request = new UpdateProjectRequest("Meu Projeto", null, ProjectStatus.Archived);

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        _taskRepoMock
            .Setup(r => r.HasInProgressTasksByProjectIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var useCase = new UpdateProjectUseCase(_projectRepoMock.Object, _taskRepoMock.Object);

        // Act
        var result = await useCase.ExecuteAsync(projectId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }
}
