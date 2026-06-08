using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Application.Features.Skills;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets.Commands;

/// <summary>
/// Admin override of AI-suggested values: title, description, story points, priority,
/// due date and required skills. Null fields are left unchanged.
/// </summary>
public record UpdateTicketCommand(
    Guid TicketId,
    string? Title,
    string? Description,
    int? StoryPoints,
    Priority? Priority,
    DateTime? DueDate,
    IReadOnlyList<string>? RequiredSkills) : IRequest;

public class UpdateTicketCommandValidator : AbstractValidator<UpdateTicketCommand>
{
    public UpdateTicketCommandValidator()
    {
        RuleFor(x => x.TicketId).NotEmpty();
        RuleFor(x => x.Title!).NotEmpty().MaximumLength(200).When(x => x.Title is not null);
        RuleFor(x => x.Description!).MaximumLength(4000).When(x => x.Description is not null);
        RuleFor(x => x.StoryPoints!.Value).InclusiveBetween(0, 100).When(x => x.StoryPoints is not null);
        RuleFor(x => x.Priority!.Value).IsInEnum().When(x => x.Priority is not null);
    }
}

public class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUser _currentUser;

    public UpdateTicketCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets
            .Include(t => t.RequiredSkills)
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken)
            ?? throw new NotFoundException(nameof(Ticket), request.TicketId);

        if (request.Title is not null) ticket.Title = request.Title.Trim();
        if (request.Description is not null) ticket.Description = request.Description.Trim();
        if (request.StoryPoints is { } sp) ticket.StoryPoints = sp;
        if (request.Priority is { } pr) ticket.Priority = pr;
        if (request.DueDate is not null) ticket.DueDate = request.DueDate;

        if (request.RequiredSkills is not null)
        {
            var skillIds = await SkillResolver.ResolveOrCreateAsync(_db, request.RequiredSkills, cancellationToken);

            ticket.RequiredSkills.Clear();
            foreach (var skillId in skillIds)
            {
                ticket.RequiredSkills.Add(new TicketRequiredSkill { SkillId = skillId });
            }
        }

        ticket.Activities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = _currentUser.UserId,
            Type = TicketActivityType.Updated,
            Description = "Ticket details updated."
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
