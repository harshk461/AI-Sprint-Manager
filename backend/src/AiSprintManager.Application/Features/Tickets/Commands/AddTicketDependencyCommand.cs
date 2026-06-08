using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets.Commands;

public record AddTicketDependencyCommand(Guid TicketId, Guid DependsOnTicketId) : IRequest;

public class AddTicketDependencyCommandValidator : AbstractValidator<AddTicketDependencyCommand>
{
    public AddTicketDependencyCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.DependsOnTicketId).NotEmpty();
        RuleFor(x => x).Must(x => x.TicketId != x.DependsOnTicketId)
            .WithMessage("A ticket cannot depend on itself.");
    }
}

public class AddTicketDependencyCommandHandler : IRequestHandler<AddTicketDependencyCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AddTicketDependencyCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task Handle(AddTicketDependencyCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Dependencies)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        var dependsOn = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == request.DependsOnTicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.DependsOnTicketId);

        if (ticket.Dependencies.Any(d => d.DependsOnTicketId == request.DependsOnTicketId))
        {
            return; // idempotent
        }

        await GuardAgainstCycleAsync(request.DependsOnTicketId, request.TicketId, cancellationToken);

        ticket.Dependencies.Add(new TicketDependency
        {
            TicketId = ticket.Id,
            DependsOnTicketId = dependsOn.Id
        });

        ticket.Activities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = _currentUser.UserId,
            Type = TicketActivityType.DependencyAdded,
            Description = $"Now depends on \"{dependsOn.Title}\"."
        });

        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Walks the dependency graph starting from <paramref name="startTicketId"/> to ensure
    /// adding the edge would not create a cycle that reaches <paramref name="targetTicketId"/>.
    /// </summary>
    private async Task GuardAgainstCycleAsync(Guid startTicketId, Guid targetTicketId, CancellationToken cancellationToken)
    {
        var edges = await _db.TicketDependencies
            .Select(d => new { d.TicketId, d.DependsOnTicketId })
            .ToListAsync(cancellationToken);

        var adjacency = edges
            .GroupBy(e => e.TicketId)
            .ToDictionary(g => g.Key, g => g.Select(e => e.DependsOnTicketId).ToList());

        var visited = new HashSet<Guid>();
        var stack = new Stack<Guid>();
        stack.Push(startTicketId);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (current == targetTicketId)
            {
                throw new BusinessRuleException("Adding this dependency would create a cycle.");
            }

            if (!visited.Add(current))
            {
                continue;
            }

            if (adjacency.TryGetValue(current, out var next))
            {
                foreach (var n in next)
                {
                    stack.Push(n);
                }
            }
        }
    }
}
