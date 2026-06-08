using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Sprints.Queries;

public record GetSprintsQuery : IRequest<IReadOnlyList<SprintDto>>;

public class GetSprintsQueryHandler : IRequestHandler<GetSprintsQuery, IReadOnlyList<SprintDto>>
{
    private readonly IApplicationDbContext _db;

    public GetSprintsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<SprintDto>> Handle(GetSprintsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Sprints
            .OrderByDescending(s => s.StartDate)
            .Select(s => new SprintDto(
                s.Id,
                s.Name,
                s.StartDate,
                s.EndDate,
                s.Status,
                s.Tickets.Count,
                s.Tickets.Sum(t => t.StoryPoints),
                s.Tickets.Where(t => t.Status == TicketStatus.Done).Sum(t => t.StoryPoints)))
            .ToListAsync(cancellationToken);
    }
}
