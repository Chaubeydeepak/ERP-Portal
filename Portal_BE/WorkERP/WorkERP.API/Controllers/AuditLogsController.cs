using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Features.AuditLogs;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.API.Controllers
{
    // History is read only: there is no way to edit or delete it
    [Route("api/audit-logs")]
    [Authorize(Policy = PermissionNames.AuditView)]
    public class AuditLogsController : ApiControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogsController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _auditLogService.GetAsync(null, null, paging, cancellationToken));

        [HttpGet("projects/{number:int}")]
        public async Task<IActionResult> ProjectHistory(int number, [FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _auditLogService.GetAsync("Project", number, paging, cancellationToken));

        [HttpGet("tasks/{number:int}")]
        public async Task<IActionResult> TaskHistory(int number, [FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _auditLogService.GetAsync("Task", number, paging, cancellationToken));

        [HttpGet("users/{number:int}")]
        public async Task<IActionResult> UserHistory(int number, [FromQuery] PageQuery paging, CancellationToken cancellationToken) =>
            Ok(await _auditLogService.GetAsync("User", number, paging, cancellationToken));
    }
}
