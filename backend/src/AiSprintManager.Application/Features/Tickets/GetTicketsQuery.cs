using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Tickets;

public record GetTicketsQuery(
    Guid? ProjectId = null,
    Guid? SprintId = null,
    Guid? AssignedTo = null,
    TicketStatus? Status = null) : IRequest<IReadOnlyList<TicketSummaryDto>>;

public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, IReadOnlyList<TicketSummaryDto>>
{
    private readonly IApplicationDbContext _db;

    public GetTicketsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<TicketSummaryDto>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Tickets.AsQueryable();

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(t => t.ProjectId == projectId);
        }

        if (request.SprintId is { } sprintId)
        {
            query = query.Where(t => t.SprintId == sprintId);
        }

        if (request.AssignedTo is { } assignedTo)
        {
            query = query.Where(t => t.AssignedTo == assignedTo);
        }

        if (request.Status is { } status)
        {
            query = query.Where(t => t.Status == status);
        }

        return await query
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new TicketSummaryDto(
                t.Id,
                t.ProjectId,
                t.RequirementId,
                t.SprintId,
                t.Title,
                t.StoryPoints,
                t.Priority,
                t.Status,
                t.AssignedTo,
                t.Assignee != null ? t.Assignee.Name : null,
                t.DueDate,
                t.RequiredSkills.Select(s => s.Skill!.Name).ToList(),
                t.Dependencies.Any(d => d.DependsOnTicket!.Status != TicketStatus.Done),
                t.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
