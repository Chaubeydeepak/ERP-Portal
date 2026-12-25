namespace WorkERP.Domain.Enums
{
    public enum TaskPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum WorkTaskStatus
    {
        Todo = 1,
        InProgress = 2,
        Done = 3,
        Blocked = 4,
        Cancelled = 5
    }
    public enum TaskType
    {
        Bug = 1,
        Feature = 2,
        Improvement = 3,
        Research = 4,
        General = 5
    }
}