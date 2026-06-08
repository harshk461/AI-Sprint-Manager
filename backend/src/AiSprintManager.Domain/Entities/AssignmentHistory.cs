using AiSprintManager.Domain.Common;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// Records each automatic (or manual override) assignment of a ticket to a user,
/// together with the deterministic score breakdown that produced the decision.
/// </summary>
public class AssignmentHistory : Entity
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; }

    public double Score { get; set; }
    public double SkillScore { get; set; }
    public double CapacityScore { get; set; }
    public double BandScore { get; set; }

    public string Reason { get; set; } = string.Empty;

    /// <summary>True when an admin manually overrode the engine's recommendation.</summary>
    public bool IsManualOverride { get; set; }
}
