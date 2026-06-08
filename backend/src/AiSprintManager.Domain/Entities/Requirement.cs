using AiSprintManager.Domain.Common;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// A high-level requirement entered by an admin. The AI breakdown engine
/// decomposes this into a set of <see cref="Ticket"/>s.
/// </summary>
public class Requirement : Entity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid CreatedBy { get; set; }
    public User? CreatedByUser { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
