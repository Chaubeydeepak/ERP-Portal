using WorkERP.Domain.Entities;

namespace WorkERP.Application.Interfaces
{
    // Each method only puts a mail in the outbox. It is saved by the caller's SaveChangesAsync,
    // so the change and its mail are stored together. A background service sends it.
    public interface IAccountEmails
    {
        void Welcome(User user, string temporaryPassword, IReadOnlyCollection<string> roles);
        void PasswordReset(User user, string temporaryPassword);
        void RolesChanged(User user, IReadOnlyCollection<string> oldRoles, IReadOnlyCollection<string> newRoles);
    }
}
