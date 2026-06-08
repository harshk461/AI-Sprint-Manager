using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

public class Sprint : Entity
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SprintStatus Status { get; set; } = SprintStatus.Planned;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
