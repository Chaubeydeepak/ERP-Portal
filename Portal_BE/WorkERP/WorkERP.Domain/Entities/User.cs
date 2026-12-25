namespace WorkERP.Domain.Entities
{
    public class User : BaseEntity
    {
        public int Number { get; set; }                  // short id used in URLs, given by the database
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = false;    // true for temporary passwords
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutEndsAt { get; set; }

        // Navigation
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}