using WorkERP.Domain.Enums;

namespace WorkERP.Application.Features.Tasks
{
    public enum TaskSort
    {
        Number,
        DueDate,
        Priority,
        Status
    }

    // Comes from the URL. Every field is optional, and all given filters must match.
    public record TaskFilter(
        string? Search = null,                  // title, description, or WERP-12
        WorkTaskStatus[]? Status = null,        // may be repeated: ?status=Todo&status=Blocked
        TaskPriority? Priority = null,
        TaskType? Type = null,
        int? ProjectNumber = null,
        int? AssigneeNumber = null,
        DateOnly? DueFrom = null,
        DateOnly? DueTo = null,
        TaskSort SortBy = TaskSort.Number,
        bool? Desc = null);

    public enum MyTaskView
    {
        All,            // every open task assigned to me
        Today,
        Overdue,
        Upcoming,       // the next 7 days
        NoDate
    }

    public record MyTaskSummary(int Open, int Today, int Overdue, int Upcoming, int NoDate);
}
