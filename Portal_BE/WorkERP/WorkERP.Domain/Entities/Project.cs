namespace WorkERP.Domain.Entities
{
    public class Project : BaseEntity
    {
        public int Number { get; set; }                  // short id used in URLs, given by the database
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
