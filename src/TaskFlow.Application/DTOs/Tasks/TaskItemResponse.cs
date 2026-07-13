using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tasks;

public record TaskItemResponse(
    Guid Id,
    string Title,
    string? Description,
    TaskFlowStatus Status,
    TaskPriority Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    Guid ProjectId);
