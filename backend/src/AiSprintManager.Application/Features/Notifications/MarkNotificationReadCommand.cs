using AiSprintManager.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Notifications;

/// <summary>Marks a single notification (or all of the user's notifications) as read.</summary>
public record MarkNotificationReadCommand(Guid? NotificationId) : IRequest;

public class MarkNotificationReadCommandHandler : IRequestHandler<MarkNotificationReadCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public MarkNotificationReadCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetRequiredUserId();

        var query = _db.Notifications.Where(n => n.UserId == userId && !n.IsRead);
        if (request.NotificationId is { } id)
        {
            query = query.Where(n => n.Id == id);
        }

        var toMark = await query.ToListAsync(cancellationToken);
        foreach (var notification in toMark)
        {
            notification.IsRead = true;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
