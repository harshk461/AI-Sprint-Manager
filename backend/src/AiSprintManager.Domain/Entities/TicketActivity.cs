using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// Append-only activity log for a ticket (status changes, assignments, comments, etc.).
/// Surfaced on the ticket detail page as "Activity History".
/// </summary>
public class TicketActivity : Entity
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid? UserId { get; set; }
    public User? User { get; set; }

    public TicketActivityType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}
