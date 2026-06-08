using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Infrastructure.Services;

public class DbNotificationService : INotificationService
{
    private readonly IApplicationDbContext _db;

    public DbNotificationService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task NotifyAsync(Guid userId, NotificationType type, string message, Guid? relatedEntityId = null, CancellationToken cancellationToken = default)
    {
        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            Type = type,
            Message = message,
            RelatedEntityId = relatedEntityId,
            IsRead = false
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
