using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    DomainTaskStatus Status,
    TaskPriority Priority);
