using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;

namespace WorkERP.Application.Features.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IApplicationDbContext _db;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly UnknownLoginTracker _unknownLogins;

        // Checked when there is no account, so the answer takes as long as for a real one
        private static string? _dummyHash;

        public AuthService(IApplicationDbContext db, IPasswordHasher passwordHasher, ITokenService tokenService,
            UnknownLoginTracker unknownLogins)
        {
            _unknownLogins = unknownLogins;
            _db = db;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

            // an inactive account answers like an unknown email
            if (user is null || !user.IsActive)
            {
                _dummyHash ??= _passwordHasher.Hash(Guid.NewGuid().ToString());
                _passwordHasher.Verify(request.Password, _dummyHash);
                return _unknownLogins.RegisterFailure(email);
            }

            if (user.LockoutEndsAt > DateTime.UtcNow)
            {
                return new LoginResult(null, LockedFor: user.LockoutEndsAt - DateTime.UtcNow);
            }

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                var failure = RegisterFailedAttempt(user);
                await _db.SaveChangesAsync(cancellationToken);
                return failure;
            }

            user.FailedLoginCount = 0;
            user.LockoutEndsAt = null;

            var response = await IssueTokensAsync(user, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return new LoginResult(response);
        }

        public async Task<AuthResponse?> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var hash = _tokenService.HashRefreshToken(request.RefreshToken);
            var stored = await _db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == hash, cancellationToken);

            if (stored is null)
            {
                return null;
            }

            // A used token came back: someone may have copied it, so end every session of this user
            if (stored.IsRevoked)
            {
                await RevokeAllTokensAsync(stored.UserId, cancellationToken);
                await _db.SaveChangesAsync(cancellationToken);
                return null;
            }

            if (stored.ExpiresAt <= DateTime.UtcNow || !stored.User.IsActive)
            {
                return null;
            }

            stored.IsRevoked = true;
            var response = await IssueTokensAsync(stored.User, cancellationToken);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;    // another request used the same token at the same moment
            }

            return response;
        }

        public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var hash = _tokenService.HashRefreshToken(request.RefreshToken);
            var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == hash, cancellationToken);

            if (stored is null || stored.IsRevoked)
            {
                return;
            }

            stored.IsRevoked = true;
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task<LoginResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user is null || !user.IsActive)
            {
                return new LoginResult(null);
            }

            if (user.LockoutEndsAt > DateTime.UtcNow)
            {
                return new LoginResult(null, LockedFor: user.LockoutEndsAt - DateTime.UtcNow);
            }

            if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            {
                var failure = RegisterFailedAttempt(user);
                await _db.SaveChangesAsync(cancellationToken);
                return failure;
            }

            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
            user.MustChangePassword = false;
            user.FailedLoginCount = 0;

            // Log out every other session, then give this one new tokens
            await RevokeAllTokensAsync(user.Id, cancellationToken);
            var response = await IssueTokensAsync(user, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return new LoginResult(response);
        }

        private static LoginResult RegisterFailedAttempt(User user)
        {
            user.FailedLoginCount++;

            if (user.FailedLoginCount >= LoginRules.MaxFailedLogins)
            {
                user.LockoutEndsAt = DateTime.UtcNow.Add(LoginRules.LockoutTime);
                user.FailedLoginCount = 0;
                return new LoginResult(null, LockedFor: LoginRules.LockoutTime);
            }

            return new LoginResult(null, LoginRules.MaxFailedLogins - user.FailedLoginCount);
        }

        private async Task RevokeAllTokensAsync(Guid userId, CancellationToken cancellationToken)
        {
            var tokens = await _db.RefreshTokens
                .Where(t => t.UserId == userId && !t.IsRevoked)
                .ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }
        }

        // Adds the new refresh token to the context. The caller saves.
        private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken cancellationToken)
        {
            var roles = new List<string>();
            var permissions = new List<string>();

            // With a temporary password the token carries no access until the password is changed
            if (!user.MustChangePassword)
            {
                var userRoles = _db.UserRoles.Where(ur => ur.UserId == user.Id);

                roles = await userRoles.Select(ur => ur.Role.Name).ToListAsync(cancellationToken);
                permissions = await userRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.Name)
                    .Distinct()
                    .ToListAsync(cancellationToken);
            }

            var accessToken = _tokenService.CreateAccessToken(user, roles, permissions);
            var refreshToken = _tokenService.CreateRefreshToken();

            // Only the hash is stored
            _db.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                Token = _tokenService.HashRefreshToken(refreshToken.Value),
                ExpiresAt = refreshToken.ExpiresAt
            });

            return new AuthResponse(
                accessToken.Value,
                accessToken.ExpiresAt,
                refreshToken.Value,
                refreshToken.ExpiresAt,
                user.MustChangePassword);
        }
    }
}
