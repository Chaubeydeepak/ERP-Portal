using WorkERP.Application.Common;
using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Users
{
    public class UserService : IUserService
    {
        private static readonly Error UserNotFound = new(ErrorType.NotFound, "User not found.");
        private static readonly Error AdminOnly = new(ErrorType.Forbidden, "Only an Admin can manage Admin accounts.");
        private static readonly Error LastAdmin = new(ErrorType.Conflict, "This is the last active Admin.");

        private readonly IApplicationDbContext _db;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ICurrentUser _currentUser;
        private readonly IAccountEmails _emails;

        public UserService(IApplicationDbContext db, IPasswordHasher passwordHasher, ICurrentUser currentUser, IAccountEmails emails)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _currentUser = currentUser;
            _emails = emails;
        }

        public Task<PagedResult<UserResponse>> GetAllAsync(PageQuery page, CancellationToken cancellationToken) =>
            Project(_db.Users.OrderBy(u => u.Number)).ToPagedAsync(page, cancellationToken);

        // The people this user may assign a task to: an Admin everyone, others employees and themselves
        public Task<List<UserOption>> GetOptionsAsync(Actor actor, CancellationToken cancellationToken) =>
            _db.Users
                .Where(u => u.IsActive)
                .Where(u => actor.IsAdmin || u.Id == actor.Id || u.UserRoles.All(ur => ur.Role.Name == RoleNames.Employee))
                .OrderBy(u => u.FullName)
                .Select(u => new UserOption(u.Number, u.FullName, u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? ""))
                .ToListAsync(cancellationToken);

        public async Task<Result<UserResponse>> GetByNumberAsync(int number, CancellationToken cancellationToken)
        {
            var user = await Project(_db.Users.Where(u => u.Number == number)).FirstOrDefaultAsync(cancellationToken);
            return user is null ? UserNotFound : Result<UserResponse>.Success(user);
        }

        public async Task<Result<UserResponse>> CreateAsync(CreateUserRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var (roles, error) = await FindRolesAsync(request.Roles, cancellationToken);
            if (error is not null) return error;
            if (!actor.IsAdmin && roles.Any(r => r.Name == RoleNames.Admin)) return AdminOnly;

            var email = request.Email.Trim().ToLowerInvariant();
            var emailUsed = new Error(ErrorType.Conflict, "A user with this email already exists.");
            if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken)) return emailUsed;

            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = email,
                PhoneNumber = request.PhoneNumber?.Trim(),
                PasswordHash = _passwordHasher.Hash(request.TemporaryPassword),
                MustChangePassword = true
            };

            foreach (var role in roles)
            {
                user.UserRoles.Add(new UserRole { RoleId = role.Id, Role = role });
            }

            _db.Users.Add(user);
            _emails.Welcome(user, request.TemporaryPassword, roles.Select(r => r.Name).ToList());

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return emailUsed;   // two requests with the same email at the same moment
            }

            return await GetByNumberAsync(user.Number, cancellationToken);
        }

        public async Task<Result<UserResponse>> UpdateAsync(int number, UpdateUserRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(number, cancellationToken);
            if (user is null) return UserNotFound;
            if (!actor.IsAdmin && IsAdmin(user)) return AdminOnly;

            if (user.IsActive && !request.IsActive)
            {
                if (user.Id == actor.Id) return new Error(ErrorType.Conflict, "You cannot deactivate yourself.");
                if (await IsLastActiveAdminAsync(user, cancellationToken)) return LastAdmin;
                await RevokeTokensAsync(user.Id, cancellationToken);
            }

            user.FullName = request.FullName.Trim();
            user.PhoneNumber = request.PhoneNumber?.Trim();
            user.IsActive = request.IsActive;

            await _db.SaveChangesAsync(cancellationToken);
            return await GetByNumberAsync(user.Number, cancellationToken);
        }

        public async Task<Result<UserResponse>> SetRolesAsync(int number, SetUserRolesRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(number, cancellationToken);
            if (user is null) return UserNotFound;

            var (roles, error) = await FindRolesAsync(request.Roles, cancellationToken);
            if (error is not null) return error;

            var willBeAdmin = roles.Any(r => r.Name == RoleNames.Admin);
            if (!actor.IsAdmin && (IsAdmin(user) || willBeAdmin)) return AdminOnly;
            if (!willBeAdmin && await IsLastActiveAdminAsync(user, cancellationToken)) return LastAdmin;

            var oldRoles = user.UserRoles.Select(ur => ur.Role.Name).OrderBy(name => name).ToList();
            var newRoles = roles.Select(r => r.Name).OrderBy(name => name).ToList();
            if (!oldRoles.SequenceEqual(newRoles)) _emails.RolesChanged(user, oldRoles, newRoles);

            var wantedIds = roles.Select(r => r.Id).ToHashSet();
            _db.UserRoles.RemoveRange(user.UserRoles.Where(ur => !wantedIds.Contains(ur.RoleId)).ToList());

            foreach (var role in roles.Where(r => user.UserRoles.All(ur => ur.RoleId != r.Id)))
            {
                _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            }

            // The user must log in again, so the new access applies
            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return await GetByNumberAsync(number, cancellationToken);
        }

        public async Task<Result> ResetPasswordAsync(int number, ResetPasswordRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(number, cancellationToken);
            if (user is null) return Result.Failure(UserNotFound.Type, UserNotFound.Message);
            if (!actor.IsAdmin && IsAdmin(user)) return Result.Failure(AdminOnly.Type, AdminOnly.Message);
            if (user.Id == actor.Id) return Result.Failure(ErrorType.Conflict, "Use change-password for your own account.");

            user.PasswordHash = _passwordHasher.Hash(request.TemporaryPassword);
            _emails.PasswordReset(user, request.TemporaryPassword);
            user.MustChangePassword = true;
            user.FailedLoginCount = 0;
            user.LockoutEndsAt = null;

            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(number, cancellationToken);
            if (user is null) return Result.Failure(UserNotFound.Type, UserNotFound.Message);
            if (!actor.IsAdmin && IsAdmin(user)) return Result.Failure(AdminOnly.Type, AdminOnly.Message);
            if (user.Id == actor.Id) return Result.Failure(ErrorType.Conflict, "You cannot delete yourself.");
            if (await IsLastActiveAdminAsync(user, cancellationToken)) return Result.Failure(LastAdmin.Type, LastAdmin.Message);

            user.IsDeleted = true;      // soft delete
            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        // Reads only what the response needs (never the password hash), with the roles
        private IQueryable<UserResponse> Project(IQueryable<User> users)
        {
            var showWho = _currentUser.Can(PermissionNames.AuditView);

            return
            users.Select(u => new UserResponse(
                u.Number,
                u.FullName,
                u.Email,
                u.PhoneNumber,
                u.IsActive,
                u.MustChangePassword,
                u.UserRoles.Select(ur => ur.Role.Name).OrderBy(name => name).ToList(),
                showWho ? _db.Users.Where(x => x.Id == u.CreatedById).Select(x => x.FullName).FirstOrDefault() : null,
                showWho ? _db.Users.Where(x => x.Id == u.UpdatedById).Select(x => x.FullName).FirstOrDefault() : null));
        }

        private IQueryable<User> UsersWithRoles() =>
            _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

        private Task<User?> FindAsync(int number, CancellationToken cancellationToken) =>
            UsersWithRoles().FirstOrDefaultAsync(u => u.Number == number, cancellationToken);

        private static bool IsAdmin(User user) => user.UserRoles.Any(ur => ur.Role.Name == RoleNames.Admin);

        private async Task<bool> IsLastActiveAdminAsync(User user, CancellationToken cancellationToken)
        {
            if (!user.IsActive || !IsAdmin(user)) return false;

            return !await _db.UserRoles.AnyAsync(
                ur => ur.UserId != user.Id && ur.Role.Name == RoleNames.Admin && ur.User.IsActive,
                cancellationToken);
        }

        private async Task<(List<Role> Roles, Error? Error)> FindRolesAsync(List<string> names, CancellationToken cancellationToken)
        {
            var wanted = names.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var roles = await _db.Roles.Where(r => wanted.Contains(r.Name)).ToListAsync(cancellationToken);

            var error = roles.Count == wanted.Count
                ? null
                : new Error(ErrorType.Validation, "One or more roles do not exist.");

            return (roles, error);
        }

        private async Task RevokeTokensAsync(Guid userId, CancellationToken cancellationToken)
        {
            var tokens = await _db.RefreshTokens
                .Where(t => t.UserId == userId && !t.IsRevoked)
                .ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }
        }
    }
}
