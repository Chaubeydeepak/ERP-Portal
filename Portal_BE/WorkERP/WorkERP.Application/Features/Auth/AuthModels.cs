namespace WorkERP.Application.Features.Auth
{
    public record LoginRequest(string Email, string Password);

    public record RefreshTokenRequest(string RefreshToken);

    public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

    public record AuthResponse(
        string AccessToken,
        DateTime AccessTokenExpiresAt,
        string RefreshToken,
        DateTime RefreshTokenExpiresAt,
        bool MustChangePassword);

    // What the browser receives: the refresh token is not here, it goes into a cookie
    public record SessionResponse(string AccessToken, DateTime AccessTokenExpiresAt, bool MustChangePassword);
}
