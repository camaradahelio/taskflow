using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record UpdateProjectRequest(string Name, string? Description, ProjectStatus Status);
