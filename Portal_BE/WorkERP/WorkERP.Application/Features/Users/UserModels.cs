namespace WorkERP.Application.Features.Users
{
    public record CreateUserRequest(string FullName, string Email, string? PhoneNumber, string TemporaryPassword, List<string> Roles);

    public record UpdateUserRequest(string FullName, string? PhoneNumber, bool IsActive);

    public record SetUserRolesRequest(List<string> Roles);

    public record ResetPasswordRequest(string TemporaryPassword);

    // For dropdowns such as "Assign to": no email, phone or role
    public record UserOption(int Number, string FullName, string Role);

    // Never contains the password hash
    public record UserResponse(
        int Number,
        string FullName,
        string Email,
        string? PhoneNumber,
        bool IsActive,
        bool MustChangePassword,
        List<string> Roles,
        string? CreatedByName,      // only with Audit.View
        string? UpdatedByName);
}
