using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Infrastructure.Data.Seed;

namespace WorkERP.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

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

            // Soft delete filters (global)
            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(r => !r.IsDeleted);
            modelBuilder.Entity<Permission>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<RefreshToken>().HasQueryFilter(t => !t.IsDeleted && !t.User.IsDeleted);
            modelBuilder.Entity<UserRole>().HasQueryFilter(ur => !ur.User.IsDeleted && !ur.Role.IsDeleted);
            modelBuilder.Entity<RolePermission>().HasQueryFilter(rp => !rp.Role.IsDeleted && !rp.Permission.IsDeleted);

            modelBuilder.SeedRolesAndPermissions();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            SetUpdatedAt();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            SetUpdatedAt();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void SetUpdatedAt()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }
        }
    }
}