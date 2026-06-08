using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Application.Features.Tickets;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Comments;

public record AddCommentCommand(Guid TicketId, string Content) : IRequest<TicketCommentDto>;

public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
    }
}

public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, TicketCommentDto>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly INotificationService _notifications;

    public AddCommentCommandHandler(IApplicationDbContext db, ICurrentUser currentUser, INotificationService notifications)
    {
        _db = db;
        _currentUser = currentUser;
        _notifications = notifications;
    }

    public async Task<TicketCommentDto> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        var userId = _currentUser.GetRequiredUserId();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        var comment = new Comment
        {
            TicketId = ticket.Id,
            UserId = userId,
            Content = request.Content.Trim()
        };
        _db.Comments.Add(comment);

        _db.TicketActivities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = userId,
            Type = TicketActivityType.CommentAdded,
            Description = "Comment added."
        });

        await _db.SaveChangesAsync(cancellationToken);

        if (ticket.AssignedTo is { } assignee && assignee != userId)
        {
            await _notifications.NotifyAsync(
                assignee,
                NotificationType.CommentAdded,
                $"{user.Name} commented on \"{ticket.Title}\".",
                ticket.Id,
                cancellationToken);
        }

        return new TicketCommentDto(comment.Id, userId, user.Name, comment.Content, comment.CreatedAt);
    }
}
