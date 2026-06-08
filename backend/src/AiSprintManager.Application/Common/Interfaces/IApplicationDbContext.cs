using AiSprintManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the EF Core DbContext so that Application handlers depend on an
/// interface rather than the concrete Infrastructure context.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Skill> Skills { get; }
    DbSet<UserSkill> UserSkills { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Project> Projects { get; }
    DbSet<Requirement> Requirements { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<TicketRequiredSkill> TicketRequiredSkills { get; }
    DbSet<TicketDependency> TicketDependencies { get; }
    DbSet<AcceptanceCriterion> AcceptanceCriteria { get; }
    DbSet<Sprint> Sprints { get; }
    DbSet<Comment> Comments { get; }
    DbSet<AssignmentHistory> AssignmentHistories { get; }
    DbSet<TicketActivity> TicketActivities { get; }
    DbSet<Notification> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
