namespace WorkERP.Shared.Constants
{
    public static class PermissionNames
    {
        public const string UsersView = "Users.View";
        public const string UsersCreate = "Users.Create";
        public const string UsersUpdate = "Users.Update";
        public const string UsersDelete = "Users.Delete";

        public const string RolesView = "Roles.View";
        public const string RolesManage = "Roles.Manage";

        public const string TasksView = "Tasks.View";          // own tasks
        public const string TasksViewAll = "Tasks.ViewAll";    // everyone's tasks
        public const string TasksCreate = "Tasks.Create";
        public const string TasksUpdate = "Tasks.Update";
        public const string TasksDelete = "Tasks.Delete";
        public const string TasksAssign = "Tasks.Assign";

        public const string MeetingsView = "Meetings.View";
        public const string MeetingsViewAll = "Meetings.ViewAll";
        public const string MeetingsCreate = "Meetings.Create";
        public const string MeetingsUpdate = "Meetings.Update";
        public const string MeetingsDelete = "Meetings.Delete";

        public const string ProjectsView = "Projects.View";
        public const string ProjectsManage = "Projects.Manage";

        public const string AuditView = "Audit.View";
    }
}
