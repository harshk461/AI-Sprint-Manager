using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

public class Notification : Entity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }

    /// <summary>Optional id of the related entity (e.g. ticket or sprint) for deep linking.</summary>
    public Guid? RelatedEntityId { get; set; }
}
