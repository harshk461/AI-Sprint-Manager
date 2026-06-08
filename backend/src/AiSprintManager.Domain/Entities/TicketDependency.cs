using AiSprintManager.Domain.Common;

namespace AiSprintManager.Domain.Entities;

/// <summary>
/// Represents "TicketId depends on DependsOnTicketId". A ticket cannot move out of
/// Backlog/Todo until all of its dependencies are Done.
/// </summary>
public class TicketDependency : Entity
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid DependsOnTicketId { get; set; }
    public Ticket? DependsOnTicket { get; set; }
}
