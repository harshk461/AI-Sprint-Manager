using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Application.Features.Tickets;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Sprints.Queries;

public record GetSprintBoardQuery(Guid SprintId) : IRequest<SprintBoardDto>;

public class GetSprintBoardQueryHandler : IRequestHandler<GetSprintBoardQuery, SprintBoardDto>
{
    private static readonly TicketStatus[] BoardColumns =
    {
        TicketStatus.Backlog,
        TicketStatus.Todo,
        TicketStatus.InProgress,
        TicketStatus.Review,
        TicketStatus.Done,
        TicketStatus.Blocked
    };

    private readonly IApplicationDbContext _db;

    public GetSprintBoardQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<SprintBoardDto> Handle(GetSprintBoardQuery request, CancellationToken cancellationToken)
    {
        var sprint = await _db.Sprints.FirstOrDefaultAsync(s => s.Id == request.SprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), request.SprintId);

        var tickets = await _db.Tickets
            .Where(t => t.SprintId == request.SprintId)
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

        var columns = BoardColumns
            .Select(status => new SprintColumnDto(
                status,
                tickets.Where(t => t.Status == status).ToList()))
            .ToList();

        var totalSp = tickets.Sum(t => t.StoryPoints);
        var completedSp = tickets.Where(t => t.Status == TicketStatus.Done).Sum(t => t.StoryPoints);
        var completedTickets = tickets.Count(t => t.Status == TicketStatus.Done);
        var completion = totalSp == 0 ? 0 : Math.Round(completedSp / (double)totalSp * 100, 1);

        var progress = new SprintProgressDto(
            totalSp,
            completedSp,
            totalSp - completedSp,
            tickets.Count,
            completedTickets,
            completion);

        return new SprintBoardDto(
            sprint.Id,
            sprint.Name,
            sprint.StartDate,
            sprint.EndDate,
            sprint.Status,
            progress,
            columns);
    }
}
