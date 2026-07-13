using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tasks;

public record TaskItemRequest(
    string Title,
    string? Description,
    TaskPriority Priority,
    DateTime? DueDate);
