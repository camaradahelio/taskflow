using TaskFlow.Domain.Common;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Tasks;

public sealed class DeleteTaskUseCase(ITaskRepository taskRepository)
{
    public async Task<Result> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await taskRepository.GetByIdAsync(id, ct);

        if (task is null)
            return Result.NotFound($"Tarefa com Id '{id}' não encontrada.");

        // Regra de negócio: somente tarefas com status Pending podem ser removidas
        if (task.Status is not DomainTaskStatus.Pending)
            return Result.UnprocessableEntity(
                $"A tarefa não pode ser excluída pois seu status é '{task.Status}'. " +
                "Somente tarefas com status 'Pending' podem ser removidas.");

        await taskRepository.DeleteAsync(task, ct);

        return Result.Success();
    }
}
