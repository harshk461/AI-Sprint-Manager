using AiSprintManager.Domain.Common;

namespace AiSprintManager.Domain.Entities;

public class Comment : Entity
{
    public Guid TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; }

    public string Content { get; set; } = string.Empty;
}
