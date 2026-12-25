namespace WorkERP.Application.Features.Users
{
    // The logged-in user who is making the request
    public record Actor(Guid Id, bool IsAdmin);

    public record CreateUserRequest(string FullName, string Email, string? PhoneNumber, string TemporaryPassword, List<string> Roles);

    public record UpdateUserRequest(string FullName, string? PhoneNumber, bool IsActive);

    public record SetUserRolesRequest(List<string> Roles);

    public record ResetPasswordRequest(string TemporaryPassword);

    // Never contains the password hash
    public record UserResponse(
        Guid Id,
        string FullName,
        string Email,
        string? PhoneNumber,
        bool IsActive,
        bool MustChangePassword,
        List<string> Roles);
}
