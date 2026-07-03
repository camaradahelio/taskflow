using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Infrastructure;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases.Projects;
using TaskFlow.Domain.Enums;

namespace TaskFlow.API.Endpoints;

public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/projects")
                       .WithTags("Projects");

        // POST /projects
        group.MapPost("/", async (
            CreateProjectRequest request,
            CreateProjectUseCase useCase,
            IValidator<CreateProjectRequest> validator,
            CancellationToken ct) =>
        {
            var validationError = await EndpointHelpers.ValidateAsync(validator, request, ct);
            if (validationError is not null) return validationError;

            var result = await useCase.ExecuteAsync(request, ct);

            return EndpointHelpers.ToHttpResult(result, project =>
                Results.Created($"/projects/{project.Id}", project));
        })
        .WithSummary("Criar projeto")
        .WithDescription("Cria um novo projeto com status 'Active'.")
        .Produces<ProjectResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // GET /projects
        group.MapGet("/", async (
            GetAllProjectsUseCase useCase,
            CancellationToken ct,
            [FromQuery] ProjectStatus? status = null) =>
        {
            var result = await useCase.ExecuteAsync(status, ct);
            return EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Listar projetos")
        .WithDescription("Retorna todos os projetos, com filtro opcional por status.")
        .Produces<IReadOnlyList<ProjectResponse>>()
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // GET /projects/{id}
        group.MapGet("/{id:guid}", async (
            Guid id,
            GetProjectByIdUseCase useCase,
            CancellationToken ct) =>
        {
            var result = await useCase.ExecuteAsync(id, ct);
            return EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Buscar projeto por ID")
        .WithDescription("Retorna o projeto com o ID informado.")
        .Produces<ProjectResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        // PATCH /projects/{id}
        group.MapPatch("/{id:guid}", async (
            Guid id,
            UpdateProjectRequest request,
            UpdateProjectUseCase useCase,
            IValidator<UpdateProjectRequest> validator,
            CancellationToken ct) =>
        {
            var validationError = await EndpointHelpers.ValidateAsync(validator, request, ct);
            if (validationError is not null) return validationError;

            var result = await useCase.ExecuteAsync(id, request, ct);
            return EndpointHelpers.ToHttpResult(result);
        })
        .WithSummary("Atualizar projeto")
        .WithDescription("Atualiza nome, descrição e status de um projeto. Não é possível arquivar um projeto com tarefas em andamento.")
        .Produces(StatusCodes.Status200OK)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
        .ProducesProblem(StatusCodes.Status500InternalServerError)
        .WithOpenApi();

        return app;
    }
}
