using Moq;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Tests.Application;

public class TaskUseCaseTests
{
    private readonly Mock<IProjectRepository> _projectRepoMock = new();
    private readonly Mock<ITaskRepository> _taskRepoMock = new();

    // ── CreateTaskUseCase ──────────────────────────────────────────────────────

    [Fact]
    public async Task CreateTaskUseCase_ShouldReturn422_WhenProjectIsArchived()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var archivedProject = new Project("Projeto Arquivado", null, DateTime.UtcNow);
        archivedProject.Update("Projeto Arquivado", null, ProjectStatus.Archived);

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(archivedProject);

        var request = new CreateTaskRequest("Tarefa", null, TaskPriority.Medium);
        var useCase = new CreateTaskUseCase(_projectRepoMock.Object, _taskRepoMock.Object, TimeProvider.System);

        // Act
        var result = await useCase.ExecuteAsync(projectId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }

    // ── DeleteTaskUseCase ──────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteTaskUseCase_ShouldReturn422_WhenTaskIsInProgress()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new TaskEntity("Tarefa", TaskPriority.Medium, Guid.NewGuid(), DateTime.UtcNow);
        task.Advance(DateTime.UtcNow);   // Pending → InProgress

        _taskRepoMock
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        var useCase = new DeleteTaskUseCase(_taskRepoMock.Object);

        // Act
        var result = await useCase.ExecuteAsync(taskId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }

    [Fact]
    public async Task DeleteTaskUseCase_ShouldReturn422_WhenTaskIsDone()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new TaskEntity("Tarefa", TaskPriority.Medium, Guid.NewGuid(), DateTime.UtcNow);
        task.Advance(DateTime.UtcNow);   // Pending → InProgress
        task.Advance(DateTime.UtcNow);   // InProgress → Done

        _taskRepoMock
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        var useCase = new DeleteTaskUseCase(_taskRepoMock.Object);

        // Act
        var result = await useCase.ExecuteAsync(taskId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }

    // ── UpdateTaskUseCase ──────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateTaskUseCase_ShouldReturn422_WhenStatusTransitionIsInvalid()
    {
        // Arrange — tarefa em InProgress, tenta retroceder para Pending
        var taskId = Guid.NewGuid();
        var task = new TaskEntity("Tarefa", TaskPriority.Medium, Guid.NewGuid(), DateTime.UtcNow);
        task.Advance(DateTime.UtcNow);   // Pending → InProgress

        _taskRepoMock
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        var request = new UpdateTaskRequest("Tarefa", null, DomainTaskStatus.Pending, TaskPriority.Medium);
        var useCase = new UpdateTaskUseCase(_taskRepoMock.Object, TimeProvider.System);

        // Act
        var result = await useCase.ExecuteAsync(taskId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }

    [Fact]
    public async Task UpdateTaskUseCase_ShouldFillCompletedAt_WhenStatusChangesToDone()
    {
        // Arrange — tarefa em InProgress, avança para Done (transição válida)
        var taskId = Guid.NewGuid();
        var task = new TaskEntity("Tarefa", TaskPriority.Medium, Guid.NewGuid(), DateTime.UtcNow);
        task.Advance(DateTime.UtcNow);   // Pending → InProgress

        _taskRepoMock
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        _taskRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<TaskEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new UpdateTaskRequest("Tarefa", null, DomainTaskStatus.Done, TaskPriority.Medium);
        var useCase = new UpdateTaskUseCase(_taskRepoMock.Object, TimeProvider.System);

        // Act
        var result = await useCase.ExecuteAsync(taskId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        task.CompletedAt.Should().NotBeNull();
    }
}
