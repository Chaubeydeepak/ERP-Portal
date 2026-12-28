using WorkERP.Application.Common;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Projects
{
    public interface IProjectService
    {
        Task<PagedResult<ProjectResponse>> GetAllAsync(PageQuery page, Actor actor, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> GetByNumberAsync(int number, Actor actor, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> CreateAsync(SaveProjectRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<ProjectResponse>> UpdateAsync(int number, SaveProjectRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken);
        Task<Result<List<ProjectMemberResponse>>> GetMembersAsync(int number, Actor actor, CancellationToken cancellationToken);
        Task<Result<List<ProjectMemberResponse>>> SetMembersAsync(int number, SetProjectMembersRequest request, Actor actor, CancellationToken cancellationToken);
    }
}
