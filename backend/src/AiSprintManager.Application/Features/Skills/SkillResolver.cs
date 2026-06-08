using AiSprintManager.Application.Common.Interfaces;
using AiSprintManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiSprintManager.Application.Features.Skills;

/// <summary>
/// Resolves a set of skill names to skill ids, creating any that don't yet exist.
/// Used when the AI suggests skills or an admin types free-form skill names on a ticket.
/// New skills are added to the change tracker but not saved here (caller owns SaveChanges).
/// </summary>
internal static class SkillResolver
{
    public static async Task<List<Guid>> ResolveOrCreateAsync(IApplicationDbContext db, IEnumerable<string> names, CancellationToken cancellationToken)
    {
        var cleaned = names
            .Select(n => n.Trim())
            .Where(n => n.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (cleaned.Count == 0)
        {
            return new List<Guid>();
        }

        var existing = await db.Skills.ToListAsync(cancellationToken);
        var map = existing.ToDictionary(s => s.Name, s => s, StringComparer.OrdinalIgnoreCase);

        var ids = new List<Guid>();
        foreach (var name in cleaned)
        {
            if (map.TryGetValue(name, out var skill))
            {
                ids.Add(skill.Id);
            }
            else
            {
                var created = new Skill { Name = name };
                db.Skills.Add(created);
                map[name] = created;
                ids.Add(created.Id);
            }
        }

        return ids;
    }
}
