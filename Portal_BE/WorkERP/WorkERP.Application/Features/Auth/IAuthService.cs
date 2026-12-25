namespace WorkERP.Application.Features.Auth
{
    // A null or false result means the request was rejected
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
        Task<AuthResponse?> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
        Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
        Task<AuthResponse?> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken);
    }
}
