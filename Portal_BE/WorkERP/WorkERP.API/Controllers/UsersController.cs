using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.Users;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Controllers
{
    [Route("api/users")]
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Policy = PermissionNames.UsersView)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
            Ok(await _userService.GetAllAsync(cancellationToken));

        [HttpGet("{id:guid}")]
        [Authorize(Policy = PermissionNames.UsersView)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _userService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost]
        [Authorize(Policy = PermissionNames.UsersCreate)]
        public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.CreateAsync(request, CurrentActor, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : ToProblem(result.Error!);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = PermissionNames.UsersUpdate)]
        public async Task<IActionResult> Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.UpdateAsync(id, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPut("{id:guid}/roles")]
        [Authorize(Policy = PermissionNames.RolesManage)]
        public async Task<IActionResult> SetRoles(Guid id, SetUserRolesRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.SetRolesAsync(id, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost("{id:guid}/reset-password")]
        [Authorize(Policy = PermissionNames.UsersUpdate)]
        public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.ResetPasswordAsync(id, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = PermissionNames.UsersDelete)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _userService.DeleteAsync(id, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }
    }
}
