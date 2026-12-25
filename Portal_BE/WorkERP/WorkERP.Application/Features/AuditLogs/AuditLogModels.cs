using System.Text.Json;

namespace WorkERP.Application.Features.AuditLogs
{
    public record AuditLogResponse(
        DateTime At,
        string? UserName,
        string Action,
        string EntityType,
        int? EntityNumber,
        string? EntityName,
        JsonElement? Changes);
}
