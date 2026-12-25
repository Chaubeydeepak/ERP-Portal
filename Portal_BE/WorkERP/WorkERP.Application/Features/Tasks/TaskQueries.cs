using WorkERP.Domain.Entities;
using WorkERP.Domain.Enums;

namespace WorkERP.Application.Features.Tasks
{
    // Each method adds WHERE or ORDER BY to the query. Nothing runs until the result is read.
    public static class TaskQueries
    {
        private const int UpcomingDays = 7;

        public static IQueryable<TaskItem> Filter(this IQueryable<TaskItem> tasks, TaskFilter filter)
        {
            var search = filter.Search?.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                // "WERP-12" or "12" also finds task number 12
                var text = search.StartsWith("WERP-", StringComparison.OrdinalIgnoreCase) ? search[5..] : search;
                int? number = int.TryParse(text, out var parsed) ? parsed : null;

                tasks = tasks.Where(t =>
                    t.Title.Contains(search) ||
                    (t.Description != null && t.Description.Contains(search)) ||
                    t.Number == number);
            }

            if (filter.Status is { Length: > 0 }) tasks = tasks.Where(t => filter.Status.Contains(t.Status));
            if (filter.Priority is not null) tasks = tasks.Where(t => t.Priority == filter.Priority);
            if (filter.Type is not null) tasks = tasks.Where(t => t.Type == filter.Type);
            if (filter.ProjectNumber is not null) tasks = tasks.Where(t => t.Project!.Number == filter.ProjectNumber);
            if (filter.AssigneeNumber is not null) tasks = tasks.Where(t => t.Assignee!.Number == filter.AssigneeNumber);
            if (filter.DueFrom is not null) tasks = tasks.Where(t => t.DueDate >= filter.DueFrom);
            if (filter.DueTo is not null) tasks = tasks.Where(t => t.DueDate <= filter.DueTo);

            return tasks;
        }

        // Number is always the last sort key, so pages do not overlap
        public static IQueryable<TaskItem> Sort(this IQueryable<TaskItem> tasks, TaskSort sortBy, bool? desc)
        {
            // Without ?desc: newest number and highest priority first, earliest due date first
            var descending = desc ?? sortBy is TaskSort.Number or TaskSort.Priority;

            return sortBy switch
            {
                TaskSort.DueDate => (descending
                        ? tasks.OrderBy(t => t.DueDate == null).ThenByDescending(t => t.DueDate)
                        : tasks.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate))    // tasks without a date go last
                    .ThenByDescending(t => t.Number),

                TaskSort.Priority => (descending ? tasks.OrderByDescending(t => t.Priority) : tasks.OrderBy(t => t.Priority))
                    .ThenByDescending(t => t.Number),

                TaskSort.Status => (descending ? tasks.OrderByDescending(t => t.Status) : tasks.OrderBy(t => t.Status))
                    .ThenByDescending(t => t.Number),

                _ => descending ? tasks.OrderByDescending(t => t.Number) : tasks.OrderBy(t => t.Number)
            };
        }

        // Done and cancelled tasks need no more attention
        public static IQueryable<TaskItem> Open(this IQueryable<TaskItem> tasks) =>
            tasks.Where(t => t.Status != WorkTaskStatus.Done && t.Status != WorkTaskStatus.Cancelled);

        public static IQueryable<TaskItem> InView(this IQueryable<TaskItem> tasks, MyTaskView view, DateOnly today)
        {
            var lastUpcomingDay = today.AddDays(UpcomingDays);

            return view switch
            {
                MyTaskView.Today => tasks.Where(t => t.DueDate == today),
                MyTaskView.Overdue => tasks.Where(t => t.DueDate < today),
                MyTaskView.Upcoming => tasks.Where(t => t.DueDate > today && t.DueDate <= lastUpcomingDay),
                MyTaskView.NoDate => tasks.Where(t => t.DueDate == null),
                _ => tasks
            };
        }
    }
}
