using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.Roles;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Controllers
{
    [Route("api/roles")]
    public class RolesController : ApiControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        [Authorize(Policy = PermissionNames.RolesView)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
            Ok(await _roleService.GetAllAsync(cancellationToken));

        [HttpGet("permissions")]
        [Authorize(Policy = PermissionNames.RolesView)]
        public async Task<IActionResult> GetPermissions(CancellationToken cancellationToken) =>
            Ok(await _roleService.GetPermissionsAsync(cancellationToken));

        [HttpPut("{id:guid}/permissions")]
        [Authorize(Policy = PermissionNames.RolesManage)]
        public async Task<IActionResult> SetPermissions(Guid id, SetRolePermissionsRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _roleService.SetPermissionsAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }
    }
}
