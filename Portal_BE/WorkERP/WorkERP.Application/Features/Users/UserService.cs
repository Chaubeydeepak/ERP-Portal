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

        public UserService(IApplicationDbContext db, IPasswordHasher passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var users = await UsersWithRoles()
                .AsNoTracking()
                .OrderBy(u => u.FullName)
                .ToListAsync(cancellationToken);

            return users.Select(ToResponse).ToList();
        }

        public async Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var user = await FindAsync(id, cancellationToken);
            return user is null ? UserNotFound : Result<UserResponse>.Success(ToResponse(user));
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

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return emailUsed;   // two requests with the same email at the same moment
            }

            return Result<UserResponse>.Success(ToResponse(user));
        }

        public async Task<Result<UserResponse>> UpdateAsync(Guid id, UpdateUserRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(id, cancellationToken);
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
            return Result<UserResponse>.Success(ToResponse(user));
        }

        public async Task<Result<UserResponse>> SetRolesAsync(Guid id, SetUserRolesRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(id, cancellationToken);
            if (user is null) return UserNotFound;

            var (roles, error) = await FindRolesAsync(request.Roles, cancellationToken);
            if (error is not null) return error;

            var willBeAdmin = roles.Any(r => r.Name == RoleNames.Admin);
            if (!actor.IsAdmin && (IsAdmin(user) || willBeAdmin)) return AdminOnly;
            if (!willBeAdmin && await IsLastActiveAdminAsync(user, cancellationToken)) return LastAdmin;

            var wantedIds = roles.Select(r => r.Id).ToHashSet();
            _db.UserRoles.RemoveRange(user.UserRoles.Where(ur => !wantedIds.Contains(ur.RoleId)).ToList());

            foreach (var role in roles.Where(r => user.UserRoles.All(ur => ur.RoleId != r.Id)))
            {
                _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
            }

            // The user must log in again, so the new access applies
            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(id, cancellationToken);
        }

        public async Task<Result> ResetPasswordAsync(Guid id, ResetPasswordRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(id, cancellationToken);
            if (user is null) return Result.Failure(UserNotFound.Type, UserNotFound.Message);
            if (!actor.IsAdmin && IsAdmin(user)) return Result.Failure(AdminOnly.Type, AdminOnly.Message);
            if (user.Id == actor.Id) return Result.Failure(ErrorType.Conflict, "Use change-password for your own account.");

            user.PasswordHash = _passwordHasher.Hash(request.TemporaryPassword);
            user.MustChangePassword = true;
            user.FailedLoginCount = 0;
            user.LockoutEndsAt = null;

            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(Guid id, Actor actor, CancellationToken cancellationToken)
        {
            var user = await FindAsync(id, cancellationToken);
            if (user is null) return Result.Failure(UserNotFound.Type, UserNotFound.Message);
            if (!actor.IsAdmin && IsAdmin(user)) return Result.Failure(AdminOnly.Type, AdminOnly.Message);
            if (user.Id == actor.Id) return Result.Failure(ErrorType.Conflict, "You cannot delete yourself.");
            if (await IsLastActiveAdminAsync(user, cancellationToken)) return Result.Failure(LastAdmin.Type, LastAdmin.Message);

            user.IsDeleted = true;      // soft delete
            await RevokeTokensAsync(user.Id, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        private IQueryable<User> UsersWithRoles() =>
            _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role);

        private Task<User?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            UsersWithRoles().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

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

        private static UserResponse ToResponse(User user) => new(
            user.Id,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.IsActive,
            user.MustChangePassword,
            user.UserRoles.Select(ur => ur.Role.Name).OrderBy(name => name).ToList());
    }
}
