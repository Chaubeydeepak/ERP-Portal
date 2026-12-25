using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.AuditLogs
{
    public interface IAuditLogService
    {
        // Leave type and number empty to get everything
        Task<PagedResult<AuditLogResponse>> GetAsync(string? entityType, int? entityNumber, PageQuery page, CancellationToken cancellationToken);
    }
}
