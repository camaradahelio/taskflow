using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public record TaskResponse(
    Guid Id,
    string Title,
    string? Description,
    DomainTaskStatus Status,
    TaskPriority Priority,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    Guid ProjectId);
