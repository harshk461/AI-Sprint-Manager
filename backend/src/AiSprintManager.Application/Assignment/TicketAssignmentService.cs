using AiSprintManager.Application.Common.Exceptions;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Assignment;

public sealed class TicketAssignmentService : ITicketAssignmentService
{
    private readonly IApplicationDbContext _db;
    private readonly IAssignmentEngine _engine;
    private readonly INotificationService _notifications;

    public TicketAssignmentService(IApplicationDbContext db, IAssignmentEngine engine, INotificationService notifications)
    {
        _db = db;
        _engine = engine;
        _notifications = notifications;
    }

    public async Task<AssignmentResult> PreviewAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await LoadTicketAsync(ticketId, cancellationToken);
        var candidates = await BuildCandidatesAsync(cancellationToken);
        return _engine.Evaluate(ToContext(ticket), candidates);
    }

    public async Task<CandidateScore?> AutoAssignAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await LoadTicketAsync(ticketId, cancellationToken);
        var candidates = await BuildCandidatesAsync(cancellationToken);

        var result = _engine.Evaluate(ToContext(ticket), candidates);
        var chosen = result.Recommended;
        if (chosen is null)
        {
            return null;
        }

        ticket.AssignedTo = chosen.UserId;

        _db.AssignmentHistories.Add(new AssignmentHistory
        {
            TicketId = ticket.Id,
            UserId = chosen.UserId,
            Score = chosen.Total,
            SkillScore = chosen.SkillScore,
            CapacityScore = chosen.CapacityScore,
            BandScore = chosen.BandScore,
            Reason = chosen.Reason,
            IsManualOverride = false
        });

        _db.TicketActivities.Add(new TicketActivity
        {
            TicketId = ticket.Id,
            UserId = null,
            Type = TicketActivityType.Assigned,
            Description = $"Auto-assigned to {chosen.Name} (score {chosen.Total:0.0})."
        });

        await _db.SaveChangesAsync(cancellationToken);

        await _notifications.NotifyAsync(
            chosen.UserId,
            NotificationType.TicketAssigned,
            $"You were assigned ticket \"{ticket.Title}\".",
            ticket.Id,
            cancellationToken);

        return chosen;
    }

    private async Task<Ticket> LoadTicketAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        var ticket = await _db.Tickets
            .Include(t => t.RequiredSkills)
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        return ticket ?? throw new NotFoundException(nameof(Ticket), ticketId);
    }

    private static TicketAssignmentContext ToContext(Ticket ticket) => new()
    {
        TicketId = ticket.Id,
        StoryPoints = ticket.StoryPoints,
        RequiredSkillIds = ticket.RequiredSkills.Select(r => r.SkillId).ToList()
    };

    private async Task<List<CandidateProfile>> BuildCandidatesAsync(CancellationToken cancellationToken)
    {
        var members = await _db.Users
            .Where(u => u.Role == Role.TeamMember)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.BandLevel,
                u.CapacityPerSprint,
                Skills = u.Skills.Select(s => new { s.SkillId, s.Proficiency }).ToList()
            })
            .ToListAsync(cancellationToken);

        // Active load = sum of story points of non-Done tickets currently assigned to each user.
        var activeLoad = await _db.Tickets
            .Where(t => t.AssignedTo != null && t.Status != TicketStatus.Done)
            .GroupBy(t => t.AssignedTo!.Value)
            .Select(g => new { UserId = g.Key, Points = g.Sum(t => t.StoryPoints) })
            .ToDictionaryAsync(x => x.UserId, x => x.Points, cancellationToken);

        return members.Select(m => new CandidateProfile
        {
            UserId = m.Id,
            Name = m.Name,
            Band = m.BandLevel,
            CapacityPerSprint = m.CapacityPerSprint,
            ActiveStoryPoints = activeLoad.GetValueOrDefault(m.Id, 0),
            Skills = m.Skills.ToDictionary(s => s.SkillId, s => s.Proficiency)
        }).ToList();
    }
}
