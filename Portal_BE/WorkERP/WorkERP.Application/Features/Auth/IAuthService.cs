namespace WorkERP.Application.Features.Auth
{
    // A null result (or a LoginResult without a Session) means the request was rejected
    public interface IAuthService
    {
        Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
        Task<AuthResponse?> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
        Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
        Task<LoginResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken);
    }
}
