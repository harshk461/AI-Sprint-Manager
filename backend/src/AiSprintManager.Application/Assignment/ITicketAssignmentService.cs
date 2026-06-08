namespace AiSprintManager.Application.Assignment;

/// <summary>
/// DB-aware orchestration around the pure <see cref="IAssignmentEngine"/>:
/// builds candidate profiles from current team state, evaluates a ticket, performs
/// the assignment, and records assignment history + notifications.
/// </summary>
public interface ITicketAssignmentService
{
    /// <summary>Evaluates candidates for a ticket without mutating anything.</summary>
    Task<AssignmentResult> PreviewAsync(Guid ticketId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Auto-assigns the ticket to the highest-scoring team member, writing assignment
    /// history and notifying the assignee. Returns the chosen candidate, or null if there
    /// are no team members to assign.
    /// </summary>
    Task<CandidateScore?> AutoAssignAsync(Guid ticketId, CancellationToken cancellationToken = default);
}
