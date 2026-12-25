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
                : Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request, [FromServices] IValidator<RefreshTokenRequest> validator, CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid) return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

            var response = await _authService.RefreshAsync(request, cancellationToken);

            return response is null
                ? Problem(statusCode: 401, title: "Invalid refresh token. Please log in again.")
                : Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshTokenRequest request, [FromServices] IValidator<RefreshTokenRequest> validator, CancellationToken cancellationToken)
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid) return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

            await _authService.LogoutAsync(request, cancellationToken);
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
                : Ok(response);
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
