namespace WorkERP.Application.Common
{
    // The logged-in user who is making the request
    public record Actor(Guid Id, bool IsAdmin, IReadOnlySet<string> Permissions)
    {
        public bool Can(string permission) => IsAdmin || Permissions.Contains(permission);
    }
}
