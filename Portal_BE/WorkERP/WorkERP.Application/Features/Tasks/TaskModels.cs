using WorkERP.Domain.Enums;

namespace WorkERP.Application.Features.Tasks
{
    // A new task always starts as Todo
    public record CreateTaskRequest(
        string Title,
        string? Description = null,
        TaskPriority Priority = TaskPriority.Medium,
        TaskType Type = TaskType.General,
        DateOnly? DueDate = null,
        int? ProjectNumber = null,
        int? AssigneeNumber = null);

    // Send every field: an empty field clears the old value
    public record UpdateTaskRequest(
        string Title,
        string? Description,
        WorkTaskStatus Status,
        TaskPriority Priority,
        TaskType Type,
        DateOnly? DueDate,
        int? ProjectNumber,
        int? AssigneeNumber);

    public record TaskResponse(
        int Number,
        string Code,            // WERP-1
        string Title,
        string? Description,
        WorkTaskStatus Status,
        TaskPriority Priority,
        TaskType Type,
        DateOnly? DueDate,
        DateTime? CompletedAt,
        int? ProjectNumber,
        string? ProjectName,
        int? CreatedByNumber,
        string? CreatedByName,
        int? AssigneeNumber,
        string? AssigneeName,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        string? UpdatedByName);      // only with Audit.View
}
