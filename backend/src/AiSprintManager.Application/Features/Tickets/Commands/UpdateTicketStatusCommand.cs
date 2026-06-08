using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets.Commands;

public record UpdateTicketStatusCommand(Guid TicketId, TicketStatus Status) : IRequest;

public class UpdateTicketStatusCommandValidator : AbstractValidator<UpdateTicketStatusCommand>
{
    public UpdateTicketStatusCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}

public class UpdateTicketStatusCommandHandler : IRequestHandler<UpdateTicketStatusCommand>
{
    // Statuses that count as actively working on / completing a ticket; require dependencies to be Done.
    private static readonly HashSet<TicketStatus> WorkStatuses =
        new() { TicketStatus.InProgress, TicketStatus.Review, TicketStatus.Done };

    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly INotificationService _notifications;

    public UpdateTicketStatusCommandHandler(IApplicationDbContext db, ICurrentUser currentUser, INotificationService notifications)
    {
        _db = db;
        _currentUser = currentUser;
        _notifications = notifications;
    }

    public async Task Handle(UpdateTicketStatusCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Dependencies)
                .ThenInclude(d => d.DependsOnTicket)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException(nameof(Ticket), request.TicketId);
        }

        if (ticket.Status == request.Status)
        {
            return;
        }

        if (WorkStatuses.Contains(request.Status))
        {
            var unmet = ticket.Dependencies
                .Where(d => d.DependsOnTicket is not null && d.DependsOnTicket.Status != TicketStatus.Done)
                .Select(d => d.DependsOnTicket!.Title)
                .ToList();

            if (unmet.Count != 0)
            {
                throw new BusinessRuleException(
                    $"Cannot move this ticket to {request.Status} until its dependencies are Done: {string.Join(", ", unmet)}.");
            }
        }

        var previous = ticket.Status;
        ticket.Status = request.Status;

        ticket.Activities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = _currentUser.UserId,
            Type = TicketActivityType.StatusChanged,
            Description = $"Status changed from {previous} to {request.Status}."
        });

        await _db.SaveChangesAsync(cancellationToken);

        if (ticket.AssignedTo is { } assignee && assignee != _currentUser.UserId)
        {
            await _notifications.NotifyAsync(
                assignee,
                NotificationType.TicketStatusChanged,
                $"Ticket \"{ticket.Title}\" moved to {request.Status}.",
                ticket.Id,
                cancellationToken);
        }
    }
}
