using WorkERP.Application.Common;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Users
{
    public interface IUserService
    {
        Task<PagedResult<UserResponse>> GetAllAsync(PageQuery page, CancellationToken cancellationToken);
        Task<List<UserOption>> GetOptionsAsync(Actor actor, CancellationToken cancellationToken);
        Task<Result<UserResponse>> GetByNumberAsync(int number, CancellationToken cancellationToken);
        Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<UserResponse>> UpdateAsync(int number, UpdateUserRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<UserResponse>> SetRolesAsync(int number, SetUserRolesRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> ResetPasswordAsync(int number, ResetPasswordRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken);
    }
}
