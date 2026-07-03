using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases.Projects;
using TaskFlow.Application.UseCases.Tasks;
using TaskFlow.Application.Validators;

namespace TaskFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Use Cases — Projetos
        services.AddScoped<CreateProjectUseCase>();
        services.AddScoped<GetAllProjectsUseCase>();
        services.AddScoped<GetProjectByIdUseCase>();
        services.AddScoped<UpdateProjectUseCase>();

        // Use Cases — Tarefas
        services.AddScoped<CreateTaskUseCase>();
        services.AddScoped<GetTasksByProjectUseCase>();
        services.AddScoped<UpdateTaskUseCase>();
        services.AddScoped<DeleteTaskUseCase>();

        // Validadores (FluentValidation)
        services.AddScoped<IValidator<CreateProjectRequest>, CreateProjectRequestValidator>();
        services.AddScoped<IValidator<UpdateProjectRequest>, UpdateProjectRequestValidator>();
        services.AddScoped<IValidator<CreateTaskRequest>, CreateTaskRequestValidator>();
        services.AddScoped<IValidator<UpdateTaskRequest>, UpdateTaskRequestValidator>();

        return services;
    }
}
