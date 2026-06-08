using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets;

public record GetTicketByIdQuery(Guid Id) : IRequest<TicketDetailDto>;

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDetailDto>
{
    private readonly IApplicationDbContext _db;

    public GetTicketByIdQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<TicketDetailDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _db.Tickets
            .Where(t => t.Id == request.Id)
            .Select(t => new TicketDetailDto(
                t.Id,
                t.ProjectId,
                t.RequirementId,
                t.SprintId,
                t.Title,
                t.Description,
                t.StoryPoints,
                t.Priority,
                t.Status,
                t.AssignedTo,
                t.Assignee != null ? t.Assignee.Name : null,
                t.DueDate,
                t.CreatedAt,
                t.RequiredSkills.Select(s => s.Skill!.Name).ToList(),
                t.AcceptanceCriteria
                    .OrderBy(a => a.Kind)
                    .Select(a => new AcceptanceCriterionDto(a.Id, a.Text, a.Kind))
                    .ToList(),
                t.Dependencies
                    .Select(d => new TicketDependencyDto(d.Id, d.DependsOnTicketId, d.DependsOnTicket!.Title, d.DependsOnTicket.Status))
                    .ToList(),
                t.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new TicketCommentDto(c.Id, c.UserId, c.User!.Name, c.Content, c.CreatedAt))
                    .ToList(),
                t.Activities
                    .OrderByDescending(a => a.CreatedAt)
                    .Select(a => new TicketActivityDto(a.Id, a.Type, a.Description, a.User != null ? a.User.Name : null, a.CreatedAt))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        return dto ?? throw new NotFoundException(nameof(Ticket), request.Id);
    }
}
