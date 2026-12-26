using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.Tasks;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.API.Controllers
{
    [Route("api/tasks")]
    public class TasksController : ApiControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        [Authorize(Policy = PermissionNames.TasksView)]
        public async Task<IActionResult> GetAll([FromQuery] TaskFilter filter, [FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _taskService.GetAllAsync(filter, paging, CurrentActor, cancellationToken));

        // Open tasks assigned to the logged-in user
        [HttpGet("my")]
        [Authorize(Policy = PermissionNames.TasksView)]
        public async Task<IActionResult> Mine([FromQuery] PageQuery paging, CancellationToken cancellationToken, [FromQuery] MyTaskView view = MyTaskView.All) =>
            Ok(await _taskService.GetMineAsync(view, paging, CurrentActor, cancellationToken));

        [HttpGet("my/summary")]
        [Authorize(Policy = PermissionNames.TasksView)]
        public async Task<IActionResult> MySummary(CancellationToken cancellationToken) =>
            Ok(await _taskService.GetMySummaryAsync(CurrentActor, cancellationToken));

        [HttpGet("{number:int}")]
        [Authorize(Policy = PermissionNames.TasksView)]
        public async Task<IActionResult> GetByNumber(int number, CancellationToken cancellationToken)
        {
            var result = await _taskService.GetByNumberAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost]
        [Authorize(Policy = PermissionNames.TasksCreate)]
        public async Task<IActionResult> Create(CreateTaskRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _taskService.CreateAsync(request, CurrentActor, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetByNumber), new { number = result.Value!.Number }, result.Value)
                : ToProblem(result.Error!);
        }

        [HttpPut("{number:int}")]
        [Authorize(Policy = PermissionNames.TasksUpdate)]
        public async Task<IActionResult> Update(int number, UpdateTaskRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _taskService.UpdateAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpDelete("{number:int}")]
        [Authorize(Policy = PermissionNames.TasksDelete)]
        public async Task<IActionResult> Delete(int number, CancellationToken cancellationToken)
        {
            var result = await _taskService.DeleteAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }
    }
}
