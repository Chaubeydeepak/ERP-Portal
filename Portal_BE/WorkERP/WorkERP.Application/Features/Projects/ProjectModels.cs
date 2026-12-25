namespace WorkERP.Application.Features.Projects
{
    public record SaveProjectRequest(string Name, string? Description);

    public record ProjectResponse(
        int Number,
        string Name,
        string? Description,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        string? CreatedByName,      // only with Audit.View
        string? UpdatedByName);
}
