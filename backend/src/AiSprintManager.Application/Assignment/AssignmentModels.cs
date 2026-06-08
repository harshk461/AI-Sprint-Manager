using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Assignment;

/// <summary>Snapshot of a candidate used by the deterministic assignment engine.</summary>
public sealed class CandidateProfile
{
    public required Guid UserId { get; init; }
    public required string Name { get; init; }
    public required BandLevel Band { get; init; }
    public required int CapacityPerSprint { get; init; }

    /// <summary>Sum of story points of the candidate's currently active (not Done) tickets.</summary>
    public required int ActiveStoryPoints { get; init; }

    /// <summary>Skill proficiencies keyed by skill id.</summary>
    public required IReadOnlyDictionary<Guid, Proficiency> Skills { get; init; }

    public int RemainingCapacity => CapacityPerSprint - ActiveStoryPoints;
}

/// <summary>The ticket being assigned.</summary>
public sealed class TicketAssignmentContext
{
    public required Guid TicketId { get; init; }
    public required int StoryPoints { get; init; }
    public required IReadOnlyCollection<Guid> RequiredSkillIds { get; init; }
}

/// <summary>A candidate's computed score with the full breakdown for auditability.</summary>
public sealed class CandidateScore
{
    public required Guid UserId { get; init; }
    public required string Name { get; init; }

    /// <summary>Final weighted score on a 0..100 scale.</summary>
    public required double Total { get; init; }

    /// <summary>Normalized 0..1 sub-scores.</summary>
    public required double SkillScore { get; init; }
    public required double CapacityScore { get; init; }
    public required double BandScore { get; init; }

    public required int RemainingCapacity { get; init; }
    public required bool IsEligible { get; init; }
    public required string Reason { get; init; }
}

public sealed class AssignmentResult
{
    public required IReadOnlyList<CandidateScore> RankedCandidates { get; init; }

    /// <summary>The top recommended candidate, or null when there are no candidates at all.</summary>
    public CandidateScore? Recommended => RankedCandidates.Count > 0 ? RankedCandidates[0] : null;
}
