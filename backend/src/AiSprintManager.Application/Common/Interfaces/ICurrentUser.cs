using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Common.Interfaces;

/// <summary>Provides access to the currently authenticated user from the request context.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    Role? Role { get; }
    bool IsAuthenticated { get; }

    /// <summary>Returns the user id or throws if the request is unauthenticated.</summary>
    Guid GetRequiredUserId();
}
