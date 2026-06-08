using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Sprints.Commands;

public record AddTicketToSprintCommand(Guid SprintId, Guid TicketId) : IRequest;

public class AddTicketToSprintCommandValidator : AbstractValidator<AddTicketToSprintCommand>
{
    public AddTicketToSprintCommandValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty();
        RuleFor(x => x.TicketId).NotEmpty();
    }
}

public class AddTicketToSprintCommandHandler : IRequestHandler<AddTicketToSprintCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AddTicketToSprintCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task Handle(AddTicketToSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _db.Sprints.FirstOrDefaultAsync(s => s.Id == request.SprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), request.SprintId);

        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        if (sprint.Status == SprintStatus.Completed)
        {
            throw new BusinessRuleException("Cannot add tickets to a completed sprint.");
        }

        ticket.SprintId = sprint.Id;

        // Tickets entering a sprint move out of the backlog into the Todo column.
        if (ticket.Status == TicketStatus.Backlog)
        {
            ticket.Status = TicketStatus.Todo;
        }

        ticket.Activities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = _currentUser.UserId,
            Type = TicketActivityType.AddedToSprint,
            Description = $"Added to sprint \"{sprint.Name}\"."
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
