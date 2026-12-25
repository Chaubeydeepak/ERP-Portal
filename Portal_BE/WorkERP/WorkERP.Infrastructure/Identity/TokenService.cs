using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Shared.Constants;

namespace WorkERP.Infrastructure.Identity
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _settings;

        public TokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public GeneratedToken CreateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimNames.Name, user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimNames.Role, role)));
            claims.AddRange(permissions.Select(permission => new Claim(ClaimNames.Permission, permission)));

            if (user.MustChangePassword)
            {
                claims.Add(new Claim(ClaimNames.MustChangePassword, "true"));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new GeneratedToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        public GeneratedToken CreateRefreshToken()
        {
            var value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            return new GeneratedToken(value, DateTime.UtcNow.AddDays(_settings.RefreshTokenDays));
        }

        // A fast hash is enough here because the token is long and random, unlike a password
        public string HashRefreshToken(string refreshToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
