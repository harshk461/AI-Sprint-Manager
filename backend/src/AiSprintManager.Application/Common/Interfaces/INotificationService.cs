using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Common.Interfaces;

/// <summary>
/// Creates in-app notifications. Implementations persist a <see cref="Domain.Entities.Notification"/>
/// (and may later fan out to email/websocket).
/// </summary>
public interface INotificationService
{
    Task NotifyAsync(Guid userId, NotificationType type, string message, Guid? relatedEntityId = null, CancellationToken cancellationToken = default);
}
