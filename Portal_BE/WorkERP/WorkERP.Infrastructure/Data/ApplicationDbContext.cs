using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Infrastructure.Data.Auditing;
using WorkERP.Infrastructure.Data.Seed;

namespace WorkERP.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly ICurrentUser _currentUser;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUser currentUser)
            : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<EmailMessage> EmailMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserRole many-to-many
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId);

            // RolePermission many-to-many
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            // Column lengths and unique indexes.
            // User, Role and Permission indexes skip soft-deleted rows, so an email or name can be used again.
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Number).UseIdentityColumn();
                entity.HasIndex(u => u.Number).IsUnique();
                entity.Property(u => u.FullName).HasMaxLength(150);
                entity.Property(u => u.Email).HasMaxLength(256);
                entity.Property(u => u.PasswordHash).HasMaxLength(200);
                entity.Property(u => u.PhoneNumber).HasMaxLength(20);
                entity.HasIndex(u => u.Email).IsUnique().HasFilter("[IsDeleted] = 0");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(r => r.Name).HasMaxLength(100);
                entity.Property(r => r.Description).HasMaxLength(500);
                entity.HasIndex(r => r.Name).IsUnique().HasFilter("[IsDeleted] = 0");
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.Property(p => p.Name).HasMaxLength(100);
                entity.Property(p => p.Description).HasMaxLength(500);
                entity.HasIndex(p => p.Name).IsUnique().HasFilter("[IsDeleted] = 0");
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.Property(t => t.Token).HasMaxLength(256);
                entity.HasIndex(t => t.Token).IsUnique();
                entity.Property(t => t.IsRevoked).IsConcurrencyToken();    // one token cannot be used twice at once
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.Property(p => p.Number).UseIdentityColumn(101, 1);    // 101, 102, ...
                entity.HasIndex(p => p.Number).IsUnique();
                entity.Property(p => p.Name).HasMaxLength(150);
                entity.Property(p => p.Description).HasMaxLength(1000);
                entity.HasIndex(p => p.Name).IsUnique().HasFilter("[IsDeleted] = 0");
                entity.HasQueryFilter(p => !p.IsDeleted);
            });

            modelBuilder.Entity<ProjectMember>(entity =>
            {
                entity.HasKey(m => new { m.ProjectId, m.UserId });
                entity.HasOne(m => m.Project).WithMany(p => p.Members).HasForeignKey(m => m.ProjectId);
                entity.HasOne(m => m.User).WithMany().HasForeignKey(m => m.UserId);
                entity.HasQueryFilter(m => !m.Project.IsDeleted && !m.User.IsDeleted);
            });

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("Tasks");
                entity.Property(t => t.Number).UseIdentityColumn();
                entity.Property(t => t.Title).HasMaxLength(200);
                entity.Property(t => t.Description).HasMaxLength(4000);
                entity.HasIndex(t => t.Number).IsUnique();

                entity.HasOne(t => t.Project).WithMany(p => p.Tasks).HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasQueryFilter(t => !t.IsDeleted);
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.Property(a => a.UserName).HasMaxLength(150);
                entity.Property(a => a.Action).HasMaxLength(30);
                entity.Property(a => a.EntityType).HasMaxLength(30);
                entity.Property(a => a.EntityName).HasMaxLength(200);
                entity.HasIndex(a => new { a.EntityType, a.EntityNumber });    // history of one item
            });

            modelBuilder.Entity<EmailMessage>(entity =>
            {
                entity.Property(m => m.ToEmail).HasMaxLength(256);
                entity.Property(m => m.Subject).HasMaxLength(200);
                entity.Property(m => m.LastError).HasMaxLength(500);
                entity.HasIndex(m => new { m.SentAt, m.NextAttemptAt });    // finding waiting mails
            });

            // Soft delete filters (global)
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(r => !r.IsDeleted);
            modelBuilder.Entity<Permission>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<RefreshToken>().HasQueryFilter(t => !t.IsDeleted && !t.User.IsDeleted);
            modelBuilder.Entity<UserRole>().HasQueryFilter(ur => !ur.User.IsDeleted && !ur.Role.IsDeleted);
            modelBuilder.Entity<RolePermission>().HasQueryFilter(rp => !rp.Role.IsDeleted && !rp.Permission.IsDeleted);

            modelBuilder.SeedRolesAndPermissions();
        }

        // The data and its history are saved in one transaction: both succeed or neither does
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            var logs = AuditTrail.Capture(this, _currentUser);
            if (logs.Count == 0) return base.SaveChanges(acceptAllChangesOnSuccess);

            using var transaction = Database.BeginTransaction();
            var saved = base.SaveChanges(true);
            AuditLogs.AddRange(logs.Select(create => create()).ToList());
            base.SaveChanges(true);
            transaction.Commit();
            return saved;
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            var logs = AuditTrail.Capture(this, _currentUser);
            if (logs.Count == 0) return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            var saved = await base.SaveChangesAsync(true, cancellationToken);
            AuditLogs.AddRange(logs.Select(create => create()).ToList());
            await base.SaveChangesAsync(true, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return saved;
        }
    }
}
