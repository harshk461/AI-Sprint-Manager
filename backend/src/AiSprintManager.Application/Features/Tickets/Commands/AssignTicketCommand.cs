using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets.Commands;

/// <summary>Manually assigns a ticket to a specific user (admin override of the engine).</summary>
public record AssignTicketCommand(Guid TicketId, Guid UserId) : IRequest;

public class AssignTicketCommandValidator : AbstractValidator<AssignTicketCommand>
{
    public AssignTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class AssignTicketCommandHandler : IRequestHandler<AssignTicketCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly INotificationService _notifications;

    public AssignTicketCommandHandler(IApplicationDbContext db, ICurrentUser currentUser, INotificationService notifications)
    {
        _db = db;
        _currentUser = currentUser;
        _notifications = notifications;
    }

    public async Task Handle(AssignTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        ticket.AssignedTo = user.Id;

        _db.AssignmentHistories.Add(new AssignmentHistory
        {
            TicketId = ticket.Id,
            UserId = user.Id,
            Score = 0,
            Reason = "Manual assignment by admin.",
            IsManualOverride = true
        });

        ticket.Activities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = _currentUser.UserId,
            Type = TicketActivityType.Assigned,
            Description = $"Manually assigned to {user.Name}."
        });

        await _db.SaveChangesAsync(cancellationToken);

        await _notifications.NotifyAsync(
            user.Id,
            NotificationType.TicketAssigned,
            $"You were assigned ticket \"{ticket.Title}\".",
            ticket.Id,
            cancellationToken);
    }
}
