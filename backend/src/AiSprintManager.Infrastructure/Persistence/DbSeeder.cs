using AiSprintManager.Application.Ai;
using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using AiSprintManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AiSprintManager.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var ai = scope.ServiceProvider.GetRequiredService<IAiPlanningService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Users.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database already seeded; skipping.");
            return;
        }

        logger.LogInformation("Seeding database...");

        var skills = new[]
        {
            new Skill { Name = "Backend" },
            new Skill { Name = "Frontend" },
            new Skill { Name = "Database" },
            new Skill { Name = "DevOps" },
            new Skill { Name = "AI" },
            new Skill { Name = "Testing" }
        };
        db.Skills.AddRange(skills);
        await db.SaveChangesAsync(cancellationToken);

        var skillMap = skills.ToDictionary(s => s.Name, s => s.Id);

        var admin = new User
        {
            Name = "Admin User",
            Email = "admin@aisprint.local",
            PasswordHash = hasher.Hash("Admin123!"),
            Role = Role.Admin,
            BandLevel = BandLevel.Lead,
            CapacityPerSprint = 20
        };

        var alice = new User
        {
            Name = "Alice Chen",
            Email = "alice@aisprint.local",
            PasswordHash = hasher.Hash("Member123!"),
            Role = Role.TeamMember,
            BandLevel = BandLevel.Senior,
            CapacityPerSprint = 15,
            Skills =
            [
                new UserSkill { SkillId = skillMap["Backend"], Proficiency = Proficiency.Expert },
                new UserSkill { SkillId = skillMap["Database"], Proficiency = Proficiency.Advanced }
            ]
        };

        var bob = new User
        {
            Name = "Bob Martinez",
            Email = "bob@aisprint.local",
            PasswordHash = hasher.Hash("Member123!"),
            Role = Role.TeamMember,
            BandLevel = BandLevel.Mid,
            CapacityPerSprint = 12,
            Skills =
            [
                new UserSkill { SkillId = skillMap["Frontend"], Proficiency = Proficiency.Advanced },
                new UserSkill { SkillId = skillMap["Testing"], Proficiency = Proficiency.Intermediate }
            ]
        };

        var carol = new User
        {
            Name = "Carol Singh",
            Email = "carol@aisprint.local",
            PasswordHash = hasher.Hash("Member123!"),
            Role = Role.TeamMember,
            BandLevel = BandLevel.Senior,
            CapacityPerSprint = 14,
            Skills =
            [
                new UserSkill { SkillId = skillMap["Backend"], Proficiency = Proficiency.Advanced },
                new UserSkill { SkillId = skillMap["DevOps"], Proficiency = Proficiency.Expert },
                new UserSkill { SkillId = skillMap["AI"], Proficiency = Proficiency.Intermediate }
            ]
        };

        db.Users.AddRange(admin, alice, bob, carol);
        await db.SaveChangesAsync(cancellationToken);

        var project = new Project
        {
            Name = "Auth Platform",
            Description = "Core authentication and user management platform.",
            Status = ProjectStatus.Active
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);

        var requirement = new Requirement
        {
            ProjectId = project.Id,
            Title = "Authentication System",
            Description = "Build complete authentication system with email login, Google OAuth, JWT and forgot password.",
            CreatedBy = admin.Id
        };
        db.Requirements.Add(requirement);
        await db.SaveChangesAsync(cancellationToken);

        var drafts = await ai.BreakdownRequirementAsync(
            new RequirementContext(requirement.Title, requirement.Description, skills.Select(s => s.Name).ToList()),
            cancellationToken);

        var tickets = new List<Ticket>();
        foreach (var draft in drafts)
        {
            var ticket = new Ticket
            {
                ProjectId = project.Id,
                RequirementId = requirement.Id,
                Title = draft.Title,
                Description = draft.Description,
                StoryPoints = Math.Clamp(draft.StoryPoints, 1, 13),
                Priority = Enum.TryParse<Priority>(draft.Priority, true, out var p) ? p : Priority.Medium,
                Status = TicketStatus.Backlog
            };

            foreach (var skillName in draft.RequiredSkills.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (skillMap.TryGetValue(skillName, out var skillId))
                {
                    ticket.RequiredSkills.Add(new TicketRequiredSkill { SkillId = skillId });
                }
            }

            foreach (var ac in draft.AcceptanceCriteria)
            {
                ticket.AcceptanceCriteria.Add(new AcceptanceCriterion { Text = ac, Kind = AcceptanceCriterionKind.AcceptanceCriteria });
            }

            foreach (var dod in draft.DefinitionOfDone)
            {
                ticket.AcceptanceCriteria.Add(new AcceptanceCriterion { Text = dod, Kind = AcceptanceCriterionKind.DefinitionOfDone });
            }

            tickets.Add(ticket);
        }

        db.Tickets.AddRange(tickets);
        await db.SaveChangesAsync(cancellationToken);

        // Wire a simple dependency chain: entity -> JWT -> login APIs
        if (tickets.Count >= 3)
        {
            db.TicketDependencies.Add(new TicketDependency { TicketId = tickets[1].Id, DependsOnTicketId = tickets[0].Id });
            db.TicketDependencies.Add(new TicketDependency { TicketId = tickets[2].Id, DependsOnTicketId = tickets[1].Id });
        }

        var sprint = new Sprint
        {
            Name = "Sprint 1",
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(14),
            Status = SprintStatus.Planned
        };
        db.Sprints.Add(sprint);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var ticket in tickets.Take(2))
        {
            ticket.SprintId = sprint.Id;
            ticket.Status = TicketStatus.Todo;
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Database seeded successfully.");
    }
}
