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

            var response = await _authService.LoginAsync(request, cancellationToken);

            // The same message for every failure, so nobody can find out which emails exist
            return response is null
                ? Problem(statusCode: 401, title: "Invalid email or password, or the account is temporarily locked.")
                : Session(response);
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
            var response = await _authService.ChangePasswordAsync(userId, request, cancellationToken);

            return response is null
                ? Problem(statusCode: 400, title: "The current password is wrong, or the account is temporarily locked.")
                : Session(response);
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
