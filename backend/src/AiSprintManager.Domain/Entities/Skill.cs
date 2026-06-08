using AiSprintManager.Domain.Common;

namespace AiSprintManager.Domain.Entities;

public class Skill : Entity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    public ICollection<TicketRequiredSkill> TicketRequiredSkills { get; set; } = new List<TicketRequiredSkill>();
}
