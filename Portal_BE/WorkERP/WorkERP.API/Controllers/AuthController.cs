using System.IdentityModel.Tokens.Jwt;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkERP.API.Authorization;
using WorkERP.Application.Features.Auth;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login(LoginRequest request, [FromServices] IValidator<LoginRequest> validator, CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid) return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

            var result = await _authService.LoginAsync(request, cancellationToken);

            // Unknown and real emails get the same answers, so nobody can find out which emails exist
            return result.Session is null
                ? Failed(401, "Invalid email or password.", result)
                : Session(result.Session);
        }

        // No body: the refresh token comes from the cookie
        [AllowAnonymous]
        [HttpPost("refresh")]
        [EnableRateLimiting("refresh")]
        public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
        {
            var token = RefreshTokenCookie.Read(Request);
            var response = token is null
                ? null
                : await _authService.RefreshAsync(new RefreshTokenRequest(token), cancellationToken);

            if (response is null)
            {
                RefreshTokenCookie.Delete(Response);
                return Problem(statusCode: 401, title: "Please log in again.");
            }

            return Session(response);
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var token = RefreshTokenCookie.Read(Request);
            if (token is not null) await _authService.LogoutAsync(new RefreshTokenRequest(token), cancellationToken);

            RefreshTokenCookie.Delete(Response);
            return NoContent();
        }

        [Authorize(Policy = PolicyNames.AllowTemporaryPassword)]
        [HttpPost("change-password")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, [FromServices] IValidator<ChangePasswordRequest> validator, CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid) return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

            // The user id comes from the token, never from the request body
            var userId = Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
            var result = await _authService.ChangePasswordAsync(userId, request, cancellationToken);

            return result.Session is null
                ? Failed(400, "The current password is wrong.", result)
                : Session(result.Session);
        }

        // Says how many tries are left, or how long the account stays locked
        private ObjectResult Failed(int status, string message, LoginResult result)
        {
            var locked = result.LockedFor is not null;
            var title = locked
                ? "Too many wrong attempts. The account is locked."
                : result.AttemptsLeft > 0
                    ? $"{message} {result.AttemptsLeft} {(result.AttemptsLeft == 1 ? "attempt" : "attempts")} left before the account is locked."
                    : message;

            var problem = ProblemDetailsFactory.CreateProblemDetails(HttpContext, status, title);
            if (locked) problem.Extensions["lockedSeconds"] = (int)Math.Ceiling(result.LockedFor!.Value.TotalSeconds);
            else problem.Extensions["attemptsLeft"] = result.AttemptsLeft;

            return new ObjectResult(problem) { StatusCode = status };
        }

        // Puts the refresh token in the cookie and the rest in the body
        private OkObjectResult Session(AuthResponse response)
        {
            RefreshTokenCookie.Write(Response, response.RefreshToken, response.RefreshTokenExpiresAt);
            return Ok(new SessionResponse(response.AccessToken, response.AccessTokenExpiresAt, response.MustChangePassword));
        }

        // Shows what is inside your access token
        [Authorize(Policy = PolicyNames.AllowTemporaryPassword)]
        [HttpGet("me")]
        public IActionResult Me() => Ok(new
        {
            Id = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value,
            Email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value,
            Name = User.Identity?.Name,
            Roles = User.FindAll(ClaimNames.Role).Select(c => c.Value),
            Permissions = User.FindAll(ClaimNames.Permission).Select(c => c.Value)
        });
    }
}
