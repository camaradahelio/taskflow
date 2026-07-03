using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Infrastructure;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.API.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Endpoints aninhados em /projects/{projectId}/tasks ────────
        var projectTasksGroup = app.MapGroup("/projects/{projectId:guid}/tasks")
                                   .WithTags("Tasks");

        // POST /projects/{projectId}/tasks
        projectTasksGroup.MapPost("/", async (
            Guid projectId,
            CreateTaskRequest request,
            CreateTaskUseCase useCase,
            IValidator<CreateTaskRequest> validator,
            CancellationToken ct) =>
        {
            var validationError = await EndpointHelpers.ValidateAsync(validator, request, ct);
            if (validationError is not null) return validationError;

            var result = await useCase.ExecuteAsync(projectId, request, ct);

            return EndpointHelpers.ToHttpResult(result, task =>
                Results.Created($"/tasks/{task.Id}", task));
        })
        .WithSummary("Criar tarefa em um projeto")
        .WithDescription("Cria uma nova tarefa com status 'Pending' no projeto informado. Não é permitido criar tarefas em projetos arquivados.")
        .Produces<TaskResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // GET /projects/{projectId}/tasks
        projectTasksGroup.MapGet("/", async (
            Guid projectId,
            GetTasksByProjectUseCase useCase,
            CancellationToken ct,
            [FromQuery] TaskFlow.Domain.Enums.TaskStatus? status = null,
            [FromQuery] TaskPriority? priority = null) =>
        {
            var result = await useCase.ExecuteAsync(projectId, status, priority, ct);
            return EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Listar tarefas de um projeto")
        .WithDescription("Retorna as tarefas do projeto informado, com filtros opcionais por status e prioridade.")
        .Produces<IReadOnlyList<TaskResponse>>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // ── Endpoints raiz em /tasks ──────────────────────────────────
        var tasksGroup = app.MapGroup("/tasks")
                            .WithTags("Tasks");

        // PATCH /tasks/{id}
        tasksGroup.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateTaskRequest request,
            UpdateTaskUseCase useCase,
            IValidator<UpdateTaskRequest> validator,
            CancellationToken ct) =>
        {
            var validationError = await EndpointHelpers.ValidateAsync(validator, request, ct);
            if (validationError is not null) return validationError;

            var result = await useCase.ExecuteAsync(id, request, ct);
            return EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Atualizar tarefa")
        .WithDescription("Atualiza título, descrição, status e prioridade de uma tarefa. O status só pode avançar: Pending → InProgress → Done.")
        .Produces(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // DELETE /tasks/{id}
        tasksGroup.MapDelete("/{id:guid}", async (
            Guid id,
            DeleteTaskUseCase useCase,
            CancellationToken ct) =>
        {
            var result = await useCase.ExecuteAsync(id, ct);

            return result.IsSuccess
                ? Results.NoContent()
                : EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Excluir tarefa")
        .WithDescription("Exclui uma tarefa. Somente tarefas com status 'Pending' podem ser removidas.")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        return app;
    }
}
