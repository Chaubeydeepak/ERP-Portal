namespace WorkERP.Domain.Entities
{
    // One line of history. It is only added, never changed, so it does not use BaseEntity.
    public class AuditLog
    {
        public long Id { get; set; }
        public DateTime At { get; set; } = DateTime.UtcNow;

        public Guid? UserId { get; set; }                       // who
        public string? UserName { get; set; }                   // copied, so it stays if the user is deleted

        public string Action { get; set; } = string.Empty;      // Created, Updated, Deleted, RoleAdded, ...
        public string EntityType { get; set; } = string.Empty;  // Project, Task, User, Role
        public int? EntityNumber { get; set; }
        public string? EntityName { get; set; }
        public string? Changes { get; set; }                    // JSON: { "Name": { "old": "a", "new": "b" } }
    }
}
