using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;
using TaskFlow.Tests.Infrastructure;

namespace TaskFlow.Tests.Integration;

public class ProjectEndpointsTests(TaskFlowWebApplicationFactory factory)
    : IClassFixture<TaskFlowWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static readonly JsonSerializerOptions _json = TaskFlowWebApplicationFactory.JsonOptions;

    [Fact]
    public async Task CreateProject_ValidPayload_Returns201WithProjectResponse()
    {
        // Arrange
        var request = new CreateProjectRequest("Novo Projeto de Integração", "Descrição do projeto");

        // Act
        var response = await _client.PostAsJsonAsync("/projects", request, _json);
        var body = await response.Content.ReadFromJsonAsync<ProjectResponse>(_json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
        body!.Name.Should().Be("Novo Projeto de Integração");
        body.Status.Should().Be(ProjectStatus.Active);
    }

    [Fact]
    public async Task CreateProject_InvalidPayload_Returns400WithValidationDetails()
    {
        // Arrange — nome com mais de 100 caracteres (viola MaximumLength(100))
        var request = new CreateProjectRequest(new string('A', 101), null);

        // Act
        var response = await _client.PostAsJsonAsync("/projects", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProjects_WithStatusFilter_Returns200WithFilteredList()
    {
        // Arrange
        var activeProject = await factory.SeedProjectAsync("Projeto Ativo para Filtro");
        await factory.SeedProjectAsync("Projeto Arquivado para Filtro", archived: true);

        // Act — solicita somente projetos ativos
        var response = await _client.GetAsync("/projects?status=Active");
        var body = await response.Content.ReadFromJsonAsync<List<ProjectResponse>>(_json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().NotBeNull();
        body.Should().Contain(p => p.Id == activeProject.Id);
        body.Should().OnlyContain(p => p.Status == ProjectStatus.Active);
    }

    [Fact]
    public async Task GetProjectById_ExistingId_Returns200WithProjectResponse()
    {
        // Arrange
        var seeded = await factory.SeedProjectAsync("Projeto GetById Integração");

        // Act
        var response = await _client.GetAsync($"/projects/{seeded.Id}");
        var body = await response.Content.ReadFromJsonAsync<ProjectResponse>(_json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body!.Id.Should().Be(seeded.Id);
        body.Name.Should().Be("Projeto GetById Integração");
    }

    [Fact]
    public async Task GetProjectById_NonExistingId_Returns404()
    {
        // Act
        var response = await _client.GetAsync($"/projects/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateProject_ValidPayload_Returns200()
    {
        // Arrange
        var seeded = await factory.SeedProjectAsync("Projeto Para Atualizar");
        var request = new UpdateProjectRequest("Projeto Atualizado com Sucesso", "Nova descrição", ProjectStatus.Active);

        // Act
        var response = await _client.PatchAsJsonAsync($"/projects/{seeded.Id}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateProject_NonExistingId_Returns404()
    {
        // Arrange
        var request = new UpdateProjectRequest("Projeto Inexistente", null, ProjectStatus.Active);

        // Act
        var response = await _client.PatchAsJsonAsync($"/projects/{Guid.NewGuid()}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateProject_ArchiveWithInProgressTasks_Returns422()
    {
        // Arrange
        var project = await factory.SeedProjectAsync("Projeto Com Tarefas Em Andamento");
        await factory.SeedTaskAsync(project.Id, status: DomainTaskStatus.InProgress);

        var request = new UpdateProjectRequest(project.Name, project.Description, ProjectStatus.Archived);

        // Act
        var response = await _client.PatchAsJsonAsync($"/projects/{project.Id}", request, _json);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }
}
