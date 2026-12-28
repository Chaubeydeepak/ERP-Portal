using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;

namespace WorkERP.Infrastructure.Data.Auditing
{
    // Fills the "who" columns and builds the history lines for the changes in the context
    public static class AuditTrail
    {
        // Never written as history
        private static readonly HashSet<string> Ignored = new()
        {
            "Id", "Number", "IsDeleted",
            "CreatedAt", "CreatedById", "UpdatedAt", "UpdatedById", "DeletedAt", "DeletedById",
            "PasswordHash", "FailedLoginCount", "LockoutEndsAt"
        };

        // Call before saving. The returned functions are run after saving, when new numbers exist.
        public static List<Func<AuditLog>> Capture(DbContext db, ICurrentUser user)
        {
            var logs = new List<Func<AuditLog>>();
            var now = DateTime.UtcNow;
            db.ChangeTracker.DetectChanges();

            foreach (var entry in db.ChangeTracker.Entries().ToList())
            {
                if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted)) continue;

                switch (entry.Entity)
                {
                    case User or Project or TaskItem:
                        var log = CaptureEntity(db, entry, (BaseEntity)entry.Entity, user, now);
                        if (log is not null) logs.Add(log);
                        break;

                    case UserRole link:
                        var roleName = db.Find<Role>(link.RoleId)?.Name;
                        var roleAction = entry.State == EntityState.Deleted ? "RoleRemoved" : "RoleAdded";
                        logs.Add(() =>
                        {
                            var target = db.Find<User>(link.UserId);
                            return Line(user, now, roleAction, "User", target?.Number, target?.FullName, Single("Role", roleName));
                        });
                        break;

                    case ProjectMember link:
                        var memberName = db.Find<User>(link.UserId)?.FullName;
                        var memberAction = entry.State == EntityState.Deleted ? "MemberRemoved" : "MemberAdded";
                        logs.Add(() =>
                        {
                            var project = db.Find<Project>(link.ProjectId);
                            return Line(user, now, memberAction, "Project", project?.Number, project?.Name, Single("Member", memberName));
                        });
                        break;

                    case RolePermission link:
                        var permissionName = db.Find<Permission>(link.PermissionId)?.Name;
                        var targetRole = db.Find<Role>(link.RoleId)?.Name;
                        var permissionAction = entry.State == EntityState.Deleted ? "PermissionRemoved" : "PermissionAdded";
                        logs.Add(() => Line(user, now, permissionAction, "Role", null, targetRole, Single("Permission", permissionName)));
                        break;
                }
            }

            return logs;
        }

        private static Func<AuditLog>? CaptureEntity(DbContext db, EntityEntry entry, BaseEntity entity, ICurrentUser user, DateTime now)
        {
            var changes = new Dictionary<string, object?>();
            string action;

            if (entry.State == EntityState.Added)
            {
                action = "Created";
                entity.CreatedById ??= user.UserId;

                foreach (var property in entry.Properties.Where(p => !Ignored.Contains(p.Metadata.Name) && p.CurrentValue is not null))
                {
                    var (name, value) = Readable(db, property.Metadata.Name, property.CurrentValue);
                    changes[name] = new { old = (object?)null, @new = value };
                }
            }
            else if (entity.IsDeleted && entry.Property(nameof(BaseEntity.IsDeleted)).IsModified)
            {
                action = "Deleted";
                entity.DeletedById = user.UserId;
                entity.DeletedAt = now;
            }
            else
            {
                action = "Updated";

                foreach (var property in entry.Properties.Where(p =>
                    !Ignored.Contains(p.Metadata.Name) && p.IsModified && !Equals(p.OriginalValue, p.CurrentValue)))
                {
                    var (name, oldValue) = Readable(db, property.Metadata.Name, property.OriginalValue);
                    var (_, newValue) = Readable(db, property.Metadata.Name, property.CurrentValue);
                    changes[name] = new { old = oldValue, @new = newValue };
                }

                // The password itself is never logged, only that it changed
                if (entity is User && entry.Property(nameof(User.PasswordHash)).IsModified)
                {
                    changes["Password"] = "changed";
                }

                // Only login counters changed: not a real edit
                if (changes.Count == 0) return null;

                entity.UpdatedAt = now;
                entity.UpdatedById = user.UserId;
            }

            var json = changes.Count == 0 ? null : JsonSerializer.Serialize(changes);

            return () => entity switch
            {
                Project p => Line(user, now, action, "Project", p.Number, p.Name, json),
                TaskItem t => Line(user, now, action, "Task", t.Number, t.Title, json),
                _ => Line(user, now, action, "User", ((User)entity).Number, ((User)entity).FullName, json)
            };
        }

        // Shows names in place of the GUIDs of related rows
        private static (string Name, object? Value) Readable(DbContext db, string property, object? value) => property switch
        {
            "ProjectId" => ("Project", value is Guid id ? db.Find<Project>(id)?.Name : null),
            "AssigneeId" => ("Assignee", value is Guid id ? db.Find<User>(id)?.FullName : null),
            _ => (property, value is Enum ? value.ToString() : value)
        };

        private static string Single(string key, string? value) =>
            JsonSerializer.Serialize(new Dictionary<string, string?> { [key] = value });

        private static AuditLog Line(ICurrentUser user, DateTime at, string action, string type, int? number, string? name, string? changes) => new()
        {
            At = at,
            UserId = user.UserId,
            UserName = user.Name ?? "System",
            Action = action,
            EntityType = type,
            EntityNumber = number,
            EntityName = name,
            Changes = changes
        };
    }
}
