namespace WorkERP.Domain.Entities
{
    // Which users work on which project (many-to-many)
    public class ProjectMember
    {
        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
