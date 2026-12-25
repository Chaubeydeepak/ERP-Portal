using WorkERP.Domain.Enums;

namespace WorkERP.Domain.Entities
{
    // Named TaskItem because .NET already has a class called Task
    public class TaskItem : BaseEntity
    {
        public int Number { get; set; }                  // given by the database, shown as WERP-1
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public WorkTaskStatus Status { get; set; } = WorkTaskStatus.Todo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public TaskType Type { get; set; } = TaskType.General;
        public DateOnly? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public Guid? ProjectId { get; set; }
        public Project? Project { get; set; }

        // Optional links: the task stays visible even if the user is deleted
        public User? CreatedBy { get; set; }

        public Guid? AssigneeId { get; set; }
        public User? Assignee { get; set; }
    }
}
