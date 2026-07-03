using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class Project
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public ProjectStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Construtor privado para uso do EF Core
    private Project() { }

    public Project(string name, string? description, DateTime createdAt)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Status = ProjectStatus.Active;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Atualiza os dados do projeto. A validação de regras de negócio
    /// (ex: não arquivar com tarefas em progresso) é responsabilidade do Use Case.
    /// </summary>
    public Result Update(string name, string? description, ProjectStatus status)
    {
        Name = name;
        Description = description;
        Status = status;

        return Result.Success();
    }
}
