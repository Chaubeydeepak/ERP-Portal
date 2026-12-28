using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.Projects;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.API.Controllers
{
    [Route("api/projects")]
    public class ProjectsController : ApiControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        [Authorize(Policy = PermissionNames.ProjectsView)]
        public async Task<IActionResult> GetAll([FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _projectService.GetAllAsync(paging, CurrentActor, cancellationToken));

        [HttpGet("{number:int}")]
        [Authorize(Policy = PermissionNames.ProjectsView)]
        public async Task<IActionResult> GetByNumber(int number, CancellationToken cancellationToken)
        {
            var result = await _projectService.GetByNumberAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpGet("{number:int}/members")]
        [Authorize(Policy = PermissionNames.ProjectsView)]
        public async Task<IActionResult> GetMembers(int number, CancellationToken cancellationToken)
        {
            var result = await _projectService.GetMembersAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPut("{number:int}/members")]
        [Authorize(Policy = PermissionNames.ProjectsManage)]
        public async Task<IActionResult> SetMembers(int number, SetProjectMembersRequest request, CancellationToken cancellationToken)
        {
            if (request.UserNumbers is null) return BadRequest();

            var result = await _projectService.SetMembersAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpPost]
        [Authorize(Policy = PermissionNames.ProjectsManage)]
        public async Task<IActionResult> Create(SaveProjectRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _projectService.CreateAsync(request, CurrentActor, cancellationToken);
            return result.IsSuccess
                ? CreatedAtAction(nameof(GetByNumber), new { number = result.Value!.Number }, result.Value)
                : ToProblem(result.Error!);
        }

        [HttpPut("{number:int}")]
        [Authorize(Policy = PermissionNames.ProjectsManage)]
        public async Task<IActionResult> Update(int number, SaveProjectRequest request, CancellationToken cancellationToken)
        {
            if (await ValidateAsync(request, cancellationToken) is { } invalid) return invalid;

            var result = await _projectService.UpdateAsync(number, request, CurrentActor, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error!);
        }

        [HttpDelete("{number:int}")]
        [Authorize(Policy = PermissionNames.ProjectsManage)]
        public async Task<IActionResult> Delete(int number, CancellationToken cancellationToken)
        {
            var result = await _projectService.DeleteAsync(number, CurrentActor, cancellationToken);
            return result.IsSuccess ? NoContent() : ToProblem(result.Error!);
        }
    }
}
