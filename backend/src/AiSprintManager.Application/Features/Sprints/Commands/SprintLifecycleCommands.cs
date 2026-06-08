using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Sprints.Commands;

public record StartSprintCommand(Guid SprintId) : IRequest;

public class StartSprintCommandValidator : AbstractValidator<StartSprintCommand>
{
    public StartSprintCommandValidator() => RuleFor(x => x.SprintId).NotEmpty();
}

public class StartSprintCommandHandler : IRequestHandler<StartSprintCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly INotificationService _notifications;

    public StartSprintCommandHandler(IApplicationDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task Handle(StartSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _db.Sprints
            .Include(s => s.Tickets)
            .FirstOrDefaultAsync(s => s.Id == request.SprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), request.SprintId);

        if (sprint.Status == SprintStatus.Active)
        {
            return;
        }

        if (sprint.Status == SprintStatus.Completed)
        {
            throw new BusinessRuleException("A completed sprint cannot be restarted.");
        }

        sprint.Status = SprintStatus.Active;
        await _db.SaveChangesAsync(cancellationToken);

        var assignees = sprint.Tickets
            .Where(t => t.AssignedTo is not null)
            .Select(t => t.AssignedTo!.Value)
            .Distinct();

        foreach (var assignee in assignees)
        {
            await _notifications.NotifyAsync(
                assignee,
                NotificationType.SprintStarted,
                $"Sprint \"{sprint.Name}\" has started.",
                sprint.Id,
                cancellationToken);
        }
    }
}

public record CompleteSprintCommand(Guid SprintId) : IRequest;

public class CompleteSprintCommandValidator : AbstractValidator<CompleteSprintCommand>
{
    public CompleteSprintCommandValidator() => RuleFor(x => x.SprintId).NotEmpty();
}

public class CompleteSprintCommandHandler : IRequestHandler<CompleteSprintCommand>
{
    private readonly IApplicationDbContext _db;

    public CompleteSprintCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(CompleteSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _db.Sprints.FirstOrDefaultAsync(s => s.Id == request.SprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), request.SprintId);

        sprint.Status = SprintStatus.Completed;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
