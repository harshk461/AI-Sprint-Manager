namespace AiSprintManager.Domain.Entities;

/// <summary>
/// Join entity describing a skill required by a ticket. Composite key (TicketId, SkillId).
/// </summary>
public class TicketRequiredSkill
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid SkillId { get; set; }
    public Skill? Skill { get; set; }
}
