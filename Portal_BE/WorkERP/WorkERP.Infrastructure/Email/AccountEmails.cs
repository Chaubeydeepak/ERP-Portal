using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Infrastructure.Data;

namespace WorkERP.Infrastructure.Email
{
    public class AccountEmails : IAccountEmails
    {
        public const string ProtectorPurpose = "WorkERP.EmailBody";

        private readonly ApplicationDbContext _db;
        private readonly IDataProtector _protector;
        private readonly EmailSettings _settings;

        public AccountEmails(ApplicationDbContext db, IDataProtectionProvider protection, IOptions<EmailSettings> settings)
        {
            _db = db;
            _protector = protection.CreateProtector(ProtectorPurpose);
            _settings = settings.Value;
        }

        public void Welcome(User user, string temporaryPassword, IReadOnlyCollection<string> roles) =>
            Add(user, "Your WorkERP account", $"""
                Your WorkERP account has been created.

                Role: {string.Join(", ", roles)}
                Login ID: {user.Email}
                Temporary password: {temporaryPassword}
                Login URL: {_settings.LoginUrl}

                You must change this password when you log in for the first time.
                """);

        public void PasswordReset(User user, string temporaryPassword) =>
            Add(user, "Your WorkERP password was reset", $"""
                An administrator has reset your password.

                Login ID: {user.Email}
                Temporary password: {temporaryPassword}
                Login URL: {_settings.LoginUrl}

                You must change this password when you log in.
                """);

        public void RolesChanged(User user, IReadOnlyCollection<string> oldRoles, IReadOnlyCollection<string> newRoles) =>
            Add(user, "Your WorkERP role has changed", $"""
                Your role in WorkERP has changed.

                Old role: {string.Join(", ", oldRoles)}
                New role: {string.Join(", ", newRoles)}

                Please log in again to use your new access.
                Login URL: {_settings.LoginUrl}
                """);

        // Encrypted, because the body can contain a password
        private void Add(User user, string subject, string text) =>
            _db.EmailMessages.Add(new EmailMessage
            {
                ToEmail = user.Email,
                Subject = subject,
                Body = _protector.Protect($"Hello {user.FullName},\n\n{text}\n")
            });
    }
}
