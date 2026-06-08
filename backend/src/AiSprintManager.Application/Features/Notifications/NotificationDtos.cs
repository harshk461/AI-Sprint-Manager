using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Notifications;

public record NotificationDto(
    Guid Id,
    NotificationType Type,
    string Message,
    bool IsRead,
    Guid? RelatedEntityId,
    DateTime CreatedAt);
