using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Roles
{
    public interface IRoleService
    {
        Task<List<RoleResponse>> GetAllAsync(CancellationToken cancellationToken);
        Task<List<string>> GetPermissionsAsync(CancellationToken cancellationToken);
        Task<Result<RoleResponse>> SetPermissionsAsync(Guid roleId, SetRolePermissionsRequest request, CancellationToken cancellationToken);
    }
}
