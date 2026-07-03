using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class TaskEntity
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public DomainTaskStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public Guid ProjectId { get; private set; }

    // Construtor privado para uso do EF Core
    private TaskEntity() { }

    public TaskEntity(string title, TaskPriority priority, Guid projectId, DateTime createdAt, string? description = null)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Status = DomainTaskStatus.Pending;
        Priority = priority;
        CreatedAt = createdAt;
        ProjectId = projectId;
    }

    /// <summary>
    /// Avança o status da tarefa seguindo o fluxo: Pending → InProgress → Done.
    /// O parâmetro completedAt é utilizado apenas na transição para Done.
    /// Retorna Result.Failure se a tarefa já estiver concluída (Status = Done).
    /// </summary>
    public Result Advance(DateTime completedAt)
    {
        if (Status is DomainTaskStatus.Done)
            return Result.Failure("A tarefa já está concluída e não pode avançar.", 422);

        Status = Status switch
        {
            DomainTaskStatus.Pending => DomainTaskStatus.InProgress,
            DomainTaskStatus.InProgress => DomainTaskStatus.Done,
            _ => Status
        };

        if (Status is DomainTaskStatus.Done)
            CompletedAt = completedAt;

        return Result.Success();
    }

    /// <summary>
    /// Atualiza os dados da tarefa, validando que a transição de status
    /// segue o fluxo permitido (nunca retroage).
    /// O parâmetro completedAt é utilizado apenas ao transicionar para Done.
    /// </summary>
    public Result Update(string title, string? description, DomainTaskStatus newStatus, TaskPriority priority, DateTime completedAt)
    {
        var transitionError = ValidateStatusTransition(Status, newStatus);
        if (transitionError is not null)
            return Result.Failure(transitionError, 422);

        Title = title;
        Description = description;
        Priority = priority;
        Status = newStatus;

        if (Status is DomainTaskStatus.Done && CompletedAt is null)
            CompletedAt = completedAt;

        return Result.Success();
    }

    /// <summary>
    /// Valida se a transição de status é permitida.
    /// Retorna null se válida, ou uma mensagem de erro se inválida.
    /// </summary>
    private static string? ValidateStatusTransition(DomainTaskStatus current, DomainTaskStatus next)
    {
        // Mesma transição (sem mudança) é sempre permitida
        if (current == next) return null;

        return (current, next) switch
        {
            (DomainTaskStatus.Pending, DomainTaskStatus.InProgress) => null,
            (DomainTaskStatus.InProgress, DomainTaskStatus.Done) => null,
            _ => $"Transição de status inválida: não é permitido mover de '{current}' para '{next}'. " +
                 "O fluxo permitido é: Pending → InProgress → Done."
        };
    }
}
