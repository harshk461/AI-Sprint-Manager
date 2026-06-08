using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Application.Features.Skills;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets.Commands;

public record CreateTicketCommand(
    Guid ProjectId,
    string Title,
    string Description,
    int StoryPoints,
    Priority Priority,
    Guid? RequirementId,
    DateTime? DueDate,
    IReadOnlyList<string> RequiredSkills) : IRequest<Guid>;

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
        RuleFor(x => x.StoryPoints).InclusiveBetween(0, 100);
        RuleFor(x => x.Priority).IsInEnum();
    }
}

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public CreateTicketCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == request.ProjectId, cancellationToken))
        {
            throw new NotFoundException(nameof(Project), request.ProjectId);
        }

        var skillIds = await SkillResolver.ResolveOrCreateAsync(_db, request.RequiredSkills, cancellationToken);

        var ticket = new Ticket
        {
            ProjectId = request.ProjectId,
            RequirementId = request.RequirementId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            StoryPoints = request.StoryPoints,
            Priority = request.Priority,
            Status = TicketStatus.Backlog,
            DueDate = request.DueDate
        };

        foreach (var skillId in skillIds)
        {
            ticket.RequiredSkills.Add(new TicketRequiredSkill { SkillId = skillId });
        }

        ticket.Activities.Add(new TicketActivity
        {
            UserId = _currentUser.UserId,
            Type = TicketActivityType.Created,
            Description = "Ticket created."
        });

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(cancellationToken);

        return ticket.Id;
    }
}
