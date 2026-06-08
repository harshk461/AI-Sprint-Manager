namespace AiSprintManager.Application.Ai;

public record RequirementContext(string Title, string Description, IReadOnlyCollection<string> KnownSkills);

/// <summary>
/// Decomposes a high-level requirement into a set of engineering ticket drafts.
/// Implemented by the real Gemini client and by a deterministic offline mock.
/// </summary>
public interface IAiPlanningService
{
    Task<IReadOnlyList<AiTicketDraft>> BreakdownRequirementAsync(RequirementContext context, CancellationToken cancellationToken = default);
}
