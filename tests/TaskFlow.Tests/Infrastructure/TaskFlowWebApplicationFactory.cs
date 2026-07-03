using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Tests.Infrastructure;

/// <summary>
/// WebApplicationFactory isolada para testes de integração.
/// Cada instância usa um banco InMemory com nome único (GUID),
/// garantindo isolamento entre classes de teste.
/// </summary>
public class TaskFlowWebApplicationFactory : WebApplicationFactory<Program>
{
    // Nome do banco capturado UMA VEZ na instanciação da factory —
    // garantia de que seeds e requests HTTP usam exatamente o mesmo DB.
    private readonly string _dbName = Guid.NewGuid().ToString();

    /// <summary>JsonSerializerOptions compartilhados entre factory e testes (enums como string).</summary>
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove o DbContextOptions registrado pela camada de infraestrutura
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<TaskFlowDbContext>));

            if (descriptor is not null)
                services.Remove(descriptor);

            // Substitui por banco InMemory com nome fixo por instância de factory
            services.AddDbContext<TaskFlowDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }

    /// <summary>
    /// Persiste um projeto diretamente no banco, sem passar pelo pipeline HTTP.
    /// Use no Arrange dos testes de integração para preparar o estado inicial.
    /// </summary>
    public async Task<ProjectResponse> SeedProjectAsync(
        string name = "Projeto de Teste",
        string? description = null,
        bool archived = false)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();

        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var project = new Project(name, description, now);
        if (archived) project.Update(name, description, ProjectStatus.Archived);

        db.Projects.Add(project);
        await db.SaveChangesAsync();

        return new(project.Id, project.Name, project.Description, project.Status, project.CreatedAt);
    }

    /// <summary>
    /// Persiste uma tarefa diretamente no banco, sem passar pelo pipeline HTTP.
    /// Use no Arrange dos testes de integração para preparar o estado inicial.
    /// </summary>
    public async Task<TaskResponse> SeedTaskAsync(
        Guid projectId,
        string title = "Tarefa de Teste",
        TaskPriority priority = TaskPriority.Medium,
        DomainTaskStatus status = DomainTaskStatus.Pending)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();

        var now = TimeProvider.System.GetUtcNow().UtcDateTime;
        var task = new TaskEntity(title, priority, projectId, now);

        // Avança o status até o estado desejado
        if (status is DomainTaskStatus.InProgress or DomainTaskStatus.Done)
            task.Advance(now);  // Pending → InProgress

        if (status is DomainTaskStatus.Done)
            task.Advance(now);  // InProgress → Done

        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return new(task.Id, task.Title, task.Description, task.Status,
                   task.Priority, task.CreatedAt, task.CompletedAt, task.ProjectId);
    }
}
