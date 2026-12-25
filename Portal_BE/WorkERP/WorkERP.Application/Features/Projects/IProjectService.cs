using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Projects
{
    public interface IProjectService
    {
        Task<PagedResult<ProjectResponse>> GetAllAsync(PageQuery page, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> GetByNumberAsync(int number, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> CreateAsync(SaveProjectRequest request, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> UpdateAsync(int number, SaveProjectRequest request, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(int number, CancellationToken cancellationToken);
    }
}
