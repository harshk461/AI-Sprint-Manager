namespace AiSprintManager.Application.Assignment;

/// <summary>
/// Deterministic (non-AI) scoring engine that ranks candidates for a ticket.
/// Pure and side-effect free so it is trivially unit-testable.
/// </summary>
public interface IAssignmentEngine
{
    AssignmentResult Evaluate(TicketAssignmentContext ticket, IReadOnlyCollection<CandidateProfile> candidates);
}
