using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record ProjectResponse(
    Guid Id,
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTime CreatedAt);
