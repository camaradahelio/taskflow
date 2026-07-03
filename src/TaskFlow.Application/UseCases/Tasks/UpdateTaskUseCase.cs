using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Repositories;

namespace TaskFlow.Application.UseCases.Tasks;

public sealed class UpdateTaskUseCase(ITaskRepository taskRepository, TimeProvider timeProvider)
{
    public async Task<Result> ExecuteAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var task = await taskRepository.GetByIdAsync(id, ct);

        if (task is null)
            return Result.NotFound($"Tarefa com Id '{id}' não encontrada.");

        // Delega a validação de transição de status para a entidade de domínio
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var updateResult = task.Update(request.Title, request.Description, request.Status, request.Priority, now);

        if (!updateResult.IsSuccess)
            return updateResult;

        await taskRepository.UpdateAsync(task, ct);

        return Result.Success();
    }
}
