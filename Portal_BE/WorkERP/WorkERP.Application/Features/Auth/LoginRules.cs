namespace WorkERP.Application.Features.Auth
{
    public static class LoginRules
    {
        public const int MaxFailedLogins = 5;
        public static readonly TimeSpan LockoutTime = TimeSpan.FromMinutes(15);
    }

    // Success: Session is set. Wrong password: AttemptsLeft. Locked: LockedFor.
    public record LoginResult(AuthResponse? Session, int AttemptsLeft = 0, TimeSpan? LockedFor = null);
}
