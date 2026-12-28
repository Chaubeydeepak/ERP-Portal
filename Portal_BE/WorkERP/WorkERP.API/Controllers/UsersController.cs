using WorkERP.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.Users;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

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
        public async Task<IActionResult> GetAll([FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _userService.GetAllAsync(paging, cancellationToken));

        // Active users to assign a task to
        [HttpGet("options")]
        [Authorize(Policy = PermissionNames.TasksAssign)]
        public async Task<IActionResult> Options(CancellationToken cancellationToken) =>
            Ok(await _userService.GetOptionsAsync(CurrentActor, cancellationToken));

        [HttpGet("{number:int}")]
        [Authorize(Policy = PermissionNames.UsersView)]
        public async Task<IActionResult> GetByNumber(int number, CancellationToken cancellationToken)
        {
            var result = await _userService.GetByNumberAsync(number, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost]
        [Authorize(Policy = PermissionNames.UsersCreate)]
        public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.CreateAsync(request, CurrentActor, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetByNumber), new { number = result.Value!.Number }, result.Value)
                : ToProblem(result.Error!);
        }

        [HttpPut("{number:int}")]
        [Authorize(Policy = PermissionNames.UsersUpdate)]
        public async Task<IActionResult> Update(int number, UpdateUserRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.UpdateAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPut("{number:int}/roles")]
        [Authorize(Policy = PermissionNames.RolesManage)]
        public async Task<IActionResult> SetRoles(int number, SetUserRolesRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.SetRolesAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost("{number:int}/reset-password")]
        [Authorize(Policy = PermissionNames.UsersUpdate)]
        public async Task<IActionResult> ResetPassword(int number, ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _userService.ResetPasswordAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }

        [HttpDelete("{number:int}")]
        [Authorize(Policy = PermissionNames.UsersDelete)]
        public async Task<IActionResult> Delete(int number, CancellationToken cancellationToken)
        {
            var result = await _userService.DeleteAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }
    }
}
