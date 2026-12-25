using WorkERP.Domain.Entities;

namespace WorkERP.Application.Interfaces
{
    public record GeneratedToken(string Value, DateTime ExpiresAt);

    public interface ITokenService
    {
        GeneratedToken CreateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
        GeneratedToken CreateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
