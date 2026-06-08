using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Application.Features.Auth.Dtos;
using AiSprintManager.Domain.Entities;

namespace AiSprintManager.Application.Features.Auth;

/// <summary>Shared helper that mints a token pair, persists the refresh token, and builds the response.</summary>
internal static class TokenIssuer
{
    public static async Task<AuthResponse> IssueAsync(IApplicationDbContext db, IJwtTokenService jwt, User user, CancellationToken cancellationToken)
    {
        var tokens = jwt.GenerateTokens(user);

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = tokens.RefreshToken,
            ExpiresAt = tokens.RefreshTokenExpiresAt
        });
        await db.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAt,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAt,
            new AuthUserDto(user.Id, user.Name, user.Email, user.Role, user.BandLevel, user.CapacityPerSprint));
    }
}
