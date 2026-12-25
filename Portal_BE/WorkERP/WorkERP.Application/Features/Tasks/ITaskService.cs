using WorkERP.Application.Common;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Tasks
{
    public interface ITaskService
    {
        Task<PagedResult<TaskResponse>> GetAllAsync(TaskFilter filter, PageQuery page, Actor actor, CancellationToken cancellationToken);
        Task<PagedResult<TaskResponse>> GetMineAsync(MyTaskView view, PageQuery page, Actor actor, CancellationToken cancellationToken);
        Task<MyTaskSummary> GetMySummaryAsync(Actor actor, CancellationToken cancellationToken);
        Task<Result<TaskResponse>> GetByNumberAsync(int number, Actor actor, CancellationToken cancellationToken);
        Task<Result<TaskResponse>> CreateAsync(CreateTaskRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<TaskResponse>> UpdateAsync(int number, UpdateTaskRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken);
    }
}
