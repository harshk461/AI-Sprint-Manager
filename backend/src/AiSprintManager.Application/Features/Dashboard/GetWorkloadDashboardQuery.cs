using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Dashboard;

public record GetWorkloadDashboardQuery : IRequest<WorkloadDashboardDto>;

public class GetWorkloadDashboardQueryHandler : IRequestHandler<GetWorkloadDashboardQuery, WorkloadDashboardDto>
{
    // Utilization thresholds (as a fraction of capacity).
    private const double OverloadedThreshold = 1.0;     // > 100% of capacity
    private const double UnderutilizedThreshold = 0.5;  // < 50% of capacity

    private readonly IApplicationDbContext _db;

    public GetWorkloadDashboardQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<WorkloadDashboardDto> Handle(GetWorkloadDashboardQuery request, CancellationToken cancellationToken)
    {
        var members = await _db.Users
            .Where(u => u.Role == Role.TeamMember)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.BandLevel,
                u.CapacityPerSprint
            })
            .ToListAsync(cancellationToken);

        var activeStats = await _db.Tickets
            .Where(t => t.AssignedTo != null && t.Status != TicketStatus.Done)
            .GroupBy(t => t.AssignedTo!.Value)
            .Select(g => new { UserId = g.Key, Points = g.Sum(t => t.StoryPoints), Count = g.Count() })
            .ToListAsync(cancellationToken);

        var pointsByUser = activeStats.ToDictionary(x => x.UserId, x => x.Points);
        var countByUser = activeStats.ToDictionary(x => x.UserId, x => x.Count);

        var rows = members.Select(m =>
        {
            var activePoints = pointsByUser.GetValueOrDefault(m.Id, 0);
            var activeCount = countByUser.GetValueOrDefault(m.Id, 0);
            var utilization = m.CapacityPerSprint <= 0 ? 0 : activePoints / (double)m.CapacityPerSprint;

            return new UserWorkloadDto(
                m.Id,
                m.Name,
                m.BandLevel,
                m.CapacityPerSprint,
                activePoints,
                activeCount,
                Math.Round(utilization * 100, 1),
                utilization > OverloadedThreshold,
                utilization < UnderutilizedThreshold);
        })
        .OrderByDescending(r => r.UtilizationPercentage)
        .ToList();

        var avgUtilization = rows.Count == 0 ? 0 : Math.Round(rows.Average(r => r.UtilizationPercentage), 1);

        return new WorkloadDashboardDto(
            rows.Count,
            rows.Count(r => r.IsOverloaded),
            rows.Count(r => r.IsUnderutilized),
            avgUtilization,
            rows);
    }
}
