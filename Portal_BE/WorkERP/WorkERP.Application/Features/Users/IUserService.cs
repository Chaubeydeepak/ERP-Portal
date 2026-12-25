using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Users
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken);
        Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result<UserResponse>> SetRolesAsync(Guid id, SetUserRolesRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> ResetPasswordAsync(Guid id, ResetPasswordRequest request, Actor actor, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(Guid id, Actor actor, CancellationToken cancellationToken);
    }
}
