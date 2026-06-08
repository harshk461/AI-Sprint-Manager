using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Auth.Dtos;

public record AuthUserDto(Guid Id, string Name, string Email, Role Role, BandLevel BandLevel, int CapacityPerSprint);

public record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    AuthUserDto User);
