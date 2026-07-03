using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Tests.Domain;

public class TaskEntityTests
{
    private static TaskEntity CreateTask() =>
        new("Título da Tarefa", TaskPriority.Medium, Guid.NewGuid(), DateTime.UtcNow);

    [Fact]
    public void Task_Create_ShouldSetDefaultStatusToPending()
    {
        // Arrange & Act
        var task = CreateTask();

        // Assert
        task.Status.Should().Be(DomainTaskStatus.Pending);
    }

    [Fact]
    public void Task_Advance_FromPending_ShouldSetStatusToInProgress()
    {
        // Arrange
        var task = CreateTask();

        // Act
        var result = task.Advance(DateTime.UtcNow);

        // Assert
        result.IsSuccess.Should().BeTrue();
        task.Status.Should().Be(DomainTaskStatus.InProgress);
    }

    [Fact]
    public void Task_Advance_FromInProgress_ShouldSetStatusToDone_AndFillCompletedAt()
    {
        // Arrange
        var task = CreateTask();
        task.Advance(DateTime.UtcNow);   // Pending → InProgress

        // Act
        var result = task.Advance(DateTime.UtcNow);   // InProgress → Done

        // Assert
        result.IsSuccess.Should().BeTrue();
        task.Status.Should().Be(DomainTaskStatus.Done);
        task.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Task_Advance_FromDone_ShouldFail_ReturnError()
    {
        // Arrange
        var task = CreateTask();
        task.Advance(DateTime.UtcNow);   // Pending → InProgress
        task.Advance(DateTime.UtcNow);   // InProgress → Done

        // Act — avançar uma tarefa Done deve retornar Result.Failure (não lançar exceção)
        var result = task.Advance(DateTime.UtcNow);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
        task.Status.Should().Be(DomainTaskStatus.Done);   // status não deve ser alterado
    }

    [Fact]
    public void Task_Update_ToLowerStatus_ShouldFail_ReturnError()
    {
        // Arrange — tarefa em InProgress
        var task = CreateTask();
        task.Advance(DateTime.UtcNow);   // Pending → InProgress

        // Act — tenta retroceder para Pending (transição inválida)
        var result = task.Update("Novo Título", null, DomainTaskStatus.Pending, TaskPriority.Medium, DateTime.UtcNow);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(422);
    }
}
