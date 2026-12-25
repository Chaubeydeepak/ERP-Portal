namespace WorkERP.Application.Features.Roles
{
    public record RoleResponse(Guid Id, string Name, string? Description, List<string> Permissions);

    public record SetRolePermissionsRequest(List<string> Permissions);
}
