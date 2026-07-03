using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;
using TaskFlow.Tests.Infrastructure;

namespace TaskFlow.Tests.Integration;

public class TaskEndpointsTests(TaskFlowWebApplicationFactory factory)
    : IClassFixture<TaskFlowWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static readonly JsonSerializerOptions _json = TaskFlowWebApplicationFactory.JsonOptions;

    [Fact]
    public async Task CreateTask_ValidPayload_Returns201WithTaskResponse()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto CreateTask Válido");
        var request = new CreateTaskRequest("Nova Tarefa de Integração", "Descrição detalhada", TaskPriority.High);

        // Act
        var response = await _client.PostAsJsonAsync($"/projects/{project.Id}/tasks", request, _json);
        var body = await response.Content.ReadFromJsonAsync<TaskResponse>(_json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        body!.Title.Should().Be("Nova Tarefa de Integração");
        body.Status.Should().Be(DomainTaskStatus.Pending);
        body.Priority.Should().Be(TaskPriority.High);
    }

    [Fact]
    public async Task CreateTask_InvalidPayload_Returns400WithValidationDetails()
    {
        // Arrange — título vazio (viola NotEmpty())
        var project = await factory.SeedProjectAsync("Projeto CreateTask Inválido");
        var request = new CreateTaskRequest(string.Empty, null, TaskPriority.Low);

        // Act
        var response = await _client.PostAsJsonAsync($"/projects/{project.Id}/tasks", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateTask_OnArchivedProject_Returns422()
    {
        // Arrange
        var archivedProject = await factory.SeedProjectAsync("Projeto Arquivado para Task", archived: true);
        var request = new CreateTaskRequest("Tarefa em Projeto Arquivado", null, TaskPriority.Medium);

        // Act
        var response = await _client.PostAsJsonAsync($"/projects/{archivedProject.Id}/tasks", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task CreateTask_NonExistingProject_Returns404()
    {
        // Arrange
        var request = new CreateTaskRequest("Tarefa Projeto Inexistente", null, TaskPriority.Medium);

        // Act
        var response = await _client.PostAsJsonAsync($"/projects/{Guid.NewGuid()}/tasks", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTasksByProject_WithFilters_Returns200WithFilteredList()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto GetTasks com Filtro");
        var pendingTask = await factory.SeedTaskAsync(project.Id, "Tarefa Pendente Filtro", TaskPriority.Low);
        var inProgressTask = await factory.SeedTaskAsync(project.Id, "Tarefa Em Andamento Filtro",
            priority: TaskPriority.Medium, status: DomainTaskStatus.InProgress);

        // Act — filtra somente InProgress
        var response = await _client.GetAsync($"/projects/{project.Id}/tasks?status=InProgress");
        var body = await response.Content.ReadFromJsonAsync<List<TaskResponse>>(_json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body.Should().Contain(t => t.Id == inProgressTask.Id);
        body.Should().NotContain(t => t.Id == pendingTask.Id);
        body.Should().OnlyContain(t => t.Status == DomainTaskStatus.InProgress);
    }

    [Fact]
    public async Task GetTasksByProject_NonExistingProject_Returns404()
    {
        // Act
        var response = await _client.GetAsync($"/projects/{Guid.NewGuid()}/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTask_ValidStatusTransition_Returns200()
    {
        // Arrange — tarefa em InProgress avança para Done
        var project = await factory.SeedProjectAsync("Projeto UpdateTask Válido");
        var task = await factory.SeedTaskAsync(project.Id, "Tarefa Avançar para Done",
            status: DomainTaskStatus.InProgress);

        var request = new UpdateTaskRequest(task.Title, task.Description, DomainTaskStatus.Done, task.Priority);

        // Act
        var response = await _client.PatchAsJsonAsync($"/tasks/{task.Id}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateTask_InvalidStatusTransition_Returns422()
    {
        // Arrange — tarefa em InProgress, tenta retroceder para Pending
        var project = await factory.SeedProjectAsync("Projeto UpdateTask Inválido");
        var task = await factory.SeedTaskAsync(project.Id, "Tarefa Retroceder Status",
            status: DomainTaskStatus.InProgress);

        var request = new UpdateTaskRequest(task.Title, task.Description, DomainTaskStatus.Pending, task.Priority);

        // Act
        var response = await _client.PatchAsJsonAsync($"/tasks/{task.Id}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task UpdateTask_NonExistingId_Returns404()
    {
        // Arrange
        var request = new UpdateTaskRequest("Tarefa Inexistente", null, DomainTaskStatus.InProgress, TaskPriority.Medium);

        // Act
        var response = await _client.PatchAsJsonAsync($"/tasks/{Guid.NewGuid()}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteTask_PendingTask_Returns204()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto DeleteTask Pending");
        var task = await factory.SeedTaskAsync(project.Id, "Tarefa Pendente para Deletar");

        // Act
        var response = await _client.DeleteAsync($"/tasks/{task.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteTask_InProgressTask_Returns422()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto DeleteTask InProgress");
        var task = await factory.SeedTaskAsync(project.Id, "Tarefa InProgress para Deletar",
            status: DomainTaskStatus.InProgress);

        // Act
        var response = await _client.DeleteAsync($"/tasks/{task.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task DeleteTask_DoneTask_Returns422()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto DeleteTask Done");
        var task = await factory.SeedTaskAsync(project.Id, "Tarefa Done para Deletar",
            status: DomainTaskStatus.Done);

        // Act
        var response = await _client.DeleteAsync($"/tasks/{task.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task DeleteTask_NonExistingId_Returns404()
    {
        // Act
        var response = await _client.DeleteAsync($"/tasks/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
