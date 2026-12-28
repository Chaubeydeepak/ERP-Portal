using System.Collections.Concurrent;

namespace WorkERP.Application.Features.Auth
{
    // Counts wrong logins for emails that have no account, with the same rules as real accounts.
    // Without it, the "attempts left" message would show which emails are registered.
    // Kept in memory, one instance for the whole app.
    public class UnknownLoginTracker
    {
        private const int MaxEntries = 10_000;    // memory stays limited
        private readonly ConcurrentDictionary<string, (int Failed, DateTime? LockedUntil)> _entries = new();

        public LoginResult RegisterFailure(string email)
        {
            if (_entries.Count >= MaxEntries) _entries.Clear();

            var now = DateTime.UtcNow;
            var entry = _entries.AddOrUpdate(email, _ => Next(0), (_, old) =>
                old.LockedUntil > now ? old : Next(old.Failed));

            return entry.LockedUntil > now
                ? new LoginResult(null, LockedFor: entry.LockedUntil - now)
                : new LoginResult(null, LoginRules.MaxFailedLogins - entry.Failed);

            (int, DateTime?) Next(int failed) => failed + 1 >= LoginRules.MaxFailedLogins
                ? (0, now.Add(LoginRules.LockoutTime))
                : (failed + 1, null);
        }
    }
}
