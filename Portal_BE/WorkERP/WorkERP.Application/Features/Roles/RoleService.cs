using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Roles
{
    public class RoleService : IRoleService
    {
        private readonly IApplicationDbContext _db;

        public RoleService(IApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<RoleResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var roles = await RolesWithPermissions()
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .ToListAsync(cancellationToken);

            return roles.Select(ToResponse).ToList();
        }

        public Task<List<string>> GetPermissionsAsync(CancellationToken cancellationToken) =>
            _db.Permissions.Select(p => p.Name).OrderBy(name => name).ToListAsync(cancellationToken);

        public async Task<Result<RoleResponse>> SetPermissionsAsync(Guid roleId, SetRolePermissionsRequest request, CancellationToken cancellationToken)
        {
            var role = await RolesWithPermissions().FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);

            if (role is null)
            {
                return new Error(ErrorType.NotFound, "Role not found.");
            }

            if (role.Name == RoleNames.Admin)
            {
                return new Error(ErrorType.Conflict, "Admin always has full access and cannot be changed.");
            }

            var wanted = request.Permissions.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var permissions = await _db.Permissions.Where(p => wanted.Contains(p.Name)).ToListAsync(cancellationToken);

            if (permissions.Count != wanted.Count)
            {
                return new Error(ErrorType.Validation, "One or more permissions do not exist.");
            }

            var wantedIds = permissions.Select(p => p.Id).ToHashSet();
            _db.RolePermissions.RemoveRange(role.RolePermissions.Where(rp => !wantedIds.Contains(rp.PermissionId)).ToList());

            foreach (var permission in permissions.Where(p => role.RolePermissions.All(rp => rp.PermissionId != p.Id)))
            {
                _db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
            }

            await _db.SaveChangesAsync(cancellationToken);

            return Result<RoleResponse>.Success(new RoleResponse(
                role.Id, role.Name, role.Description,
                permissions.Select(p => p.Name).OrderBy(name => name).ToList()));
        }

        private IQueryable<Role> RolesWithPermissions() =>
            _db.Roles.Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission);

        private static RoleResponse ToResponse(Role role) => new(
            role.Id,
            role.Name,
            role.Description,
            role.RolePermissions.Select(rp => rp.Permission.Name).OrderBy(name => name).ToList());
    }
}
