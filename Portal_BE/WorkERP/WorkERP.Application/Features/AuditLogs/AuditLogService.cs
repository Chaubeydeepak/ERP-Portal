using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Common;
using WorkERP.Application.Interfaces;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.AuditLogs
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IApplicationDbContext _db;

        public AuditLogService(IApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<PagedResult<AuditLogResponse>> GetAsync(string? entityType, int? entityNumber, PageQuery page, CancellationToken cancellationToken)
        {
            var query = _db.AuditLogs.AsNoTracking();

            if (entityType is not null)
            {
                query = query.Where(a => a.EntityType == entityType && a.EntityNumber == entityNumber);
            }

            var result = await query.OrderByDescending(a => a.Id).ToPagedAsync(page, cancellationToken);

            var items = result.Items.Select(a => new AuditLogResponse(
                DateTime.SpecifyKind(a.At, DateTimeKind.Utc), a.UserName, a.Action, a.EntityType, a.EntityNumber, a.EntityName,
                a.Changes is null ? null : JsonSerializer.Deserialize<JsonElement>(a.Changes))).ToList();

            return new PagedResult<AuditLogResponse>(items, result.Page, result.PageSize, result.TotalCount);
        }
    }
}
