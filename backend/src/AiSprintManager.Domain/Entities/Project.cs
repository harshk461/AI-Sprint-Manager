using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

public class Project : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    public ICollection<Requirement> Requirements { get; set; } = new List<Requirement>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
