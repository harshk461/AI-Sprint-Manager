using AiSprintManager.Domain.Entities;

namespace AiSprintManager.Application.Common.Interfaces;

public record TokenPair(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken, DateTime RefreshTokenExpiresAt);

public interface IJwtTokenService
{
    TokenPair GenerateTokens(User user);

    /// <summary>Creates a fresh, cryptographically random refresh token string + expiry.</summary>
    (string token, DateTime expiresAt) GenerateRefreshToken();
}
