using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

public class Ticket : Entity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public Guid? RequirementId { get; set; }
    public Requirement? Requirement { get; set; }

    public Guid? SprintId { get; set; }
    public Sprint? Sprint { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int StoryPoints { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Backlog;

    public Guid? AssignedTo { get; set; }
    public User? Assignee { get; set; }

    public DateTime? DueDate { get; set; }

    public ICollection<TicketRequiredSkill> RequiredSkills { get; set; } = new List<TicketRequiredSkill>();
    public ICollection<AcceptanceCriterion> AcceptanceCriteria { get; set; } = new List<AcceptanceCriterion>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<TicketActivity> Activities { get; set; } = new List<TicketActivity>();

    /// <summary>Tickets that this ticket depends on (must be Done before this can start).</summary>
    public ICollection<TicketDependency> Dependencies { get; set; } = new List<TicketDependency>();

    /// <summary>Tickets that depend on this one.</summary>
    public ICollection<TicketDependency> Dependents { get; set; } = new List<TicketDependency>();
}
