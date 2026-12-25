using Microsoft.EntityFrameworkCore;
using WorkERP.Domain.Entities;
using WorkERP.Shared.Constants;

namespace WorkERP.Infrastructure.Data.Seed
{
    // Starting roles and permissions. After editing this file, add a new migration.
    public static class RolePermissionSeed
    {
        // Seed data needs fixed values, otherwise every migration would see a change
        private static readonly DateTime SeedDate = new(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);

        public static readonly Guid AdminRoleId = new("a0000000-0000-0000-0000-000000000001");
        private static readonly Guid ManagerRoleId = new("a0000000-0000-0000-0000-000000000002");
        private static readonly Guid EmployeeRoleId = new("a0000000-0000-0000-0000-000000000003");

        // The number makes the permission Id. Never reuse or change a number.
        private static readonly (int Number, string Name)[] Permissions =
        {
            (1, PermissionNames.UsersView),
            (2, PermissionNames.UsersCreate),
            (3, PermissionNames.UsersUpdate),
            (4, PermissionNames.UsersDelete),
            (5, PermissionNames.RolesView),
            (6, PermissionNames.RolesManage),
            (7, PermissionNames.TasksView),
            (8, PermissionNames.TasksViewAll),
            (9, PermissionNames.TasksCreate),
            (10, PermissionNames.TasksUpdate),
            (11, PermissionNames.TasksDelete),
            (12, PermissionNames.TasksAssign),
            (13, PermissionNames.MeetingsView),
            (14, PermissionNames.MeetingsViewAll),
            (15, PermissionNames.MeetingsCreate),
            (16, PermissionNames.MeetingsUpdate),
            (17, PermissionNames.MeetingsDelete),
            (18, PermissionNames.ProjectsView),
            (19, PermissionNames.ProjectsManage),
            (20, PermissionNames.AuditView)
        };

        // Manager: everything with tasks and meetings, can see users but not manage them
        private static readonly string[] ManagerPermissions =
        {
            PermissionNames.UsersView,
            PermissionNames.TasksView,
            PermissionNames.TasksViewAll,
            PermissionNames.TasksCreate,
            PermissionNames.TasksUpdate,
            PermissionNames.TasksDelete,
            PermissionNames.TasksAssign,
            PermissionNames.MeetingsView,
            PermissionNames.MeetingsViewAll,
            PermissionNames.MeetingsCreate,
            PermissionNames.MeetingsUpdate,
            PermissionNames.MeetingsDelete,
            PermissionNames.ProjectsView,
            PermissionNames.ProjectsManage
        };

        private static readonly string[] EmployeePermissions =
        {
            PermissionNames.TasksView,
            PermissionNames.TasksCreate,
            PermissionNames.TasksUpdate,
            PermissionNames.MeetingsView,
            PermissionNames.ProjectsView
        };

        public static void SeedRolesAndPermissions(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                CreateRole(AdminRoleId, RoleNames.Admin, "Full access"),
                CreateRole(ManagerRoleId, RoleNames.Manager, "Manages tasks and meetings"),
                CreateRole(EmployeeRoleId, RoleNames.Employee, "Works on own tasks"));

            modelBuilder.Entity<Permission>().HasData(
                Permissions.Select(p => new Permission
                {
                    Id = PermissionId(p.Number),
                    Name = p.Name,
                    CreatedAt = SeedDate
                }));

            modelBuilder.Entity<RolePermission>().HasData(
                Link(ManagerRoleId, ManagerPermissions)
                    .Concat(Link(EmployeeRoleId, EmployeePermissions)));
        }

        private static Role CreateRole(Guid id, string name, string description) =>
            new() { Id = id, Name = name, Description = description, CreatedAt = SeedDate };

        private static Guid PermissionId(int number) =>
            new($"b0000000-0000-0000-0000-{number:D12}");

        private static IEnumerable<RolePermission> Link(Guid roleId, string[] names) =>
            names.Select(name => new RolePermission
            {
                RoleId = roleId,
                PermissionId = PermissionId(Permissions.Single(p => p.Name == name).Number)
            });
    }
}
