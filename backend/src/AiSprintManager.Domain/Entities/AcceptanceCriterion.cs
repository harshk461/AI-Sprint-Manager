using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// A single acceptance-criteria or definition-of-done line item attached to a ticket.
/// AI-generated during requirement breakdown but editable by admins.
/// </summary>
public class AcceptanceCriterion : Entity
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public string Text { get; set; } = string.Empty;
    public AcceptanceCriterionKind Kind { get; set; } = AcceptanceCriterionKind.AcceptanceCriteria;
}
