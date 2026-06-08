using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// Join entity linking a user to a skill with a proficiency level.
/// Composite key (UserId, SkillId).
/// </summary>
public class UserSkill
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public Guid SkillId { get; set; }
    public Skill? Skill { get; set; }

    public Proficiency Proficiency { get; set; } = Proficiency.Intermediate;
}
