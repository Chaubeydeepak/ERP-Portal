using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WorkERP.Application.Interfaces;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Authorization
{
    // Reads the current user from the access token
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContext;

        public CurrentUser(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
        }

        private ClaimsPrincipal? User => _httpContext.HttpContext?.User;

        public Guid? UserId =>
            Guid.TryParse(User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;

        public string? Name => User?.FindFirst(ClaimNames.Name)?.Value;

        public bool Can(string permission) =>
            User is not null &&
            (User.IsInRole(RoleNames.Admin) || User.HasClaim(ClaimNames.Permission, permission));
    }
}
