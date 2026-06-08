using System.Globalization;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Assignment;

/// <summary>
/// Deterministic ticket-assignment scoring.
///
/// Score = 0.50 * SkillMatch + 0.30 * AvailableCapacity + 0.20 * BandLevel  (scaled to 0..100)
///
///  - SkillMatch:    fraction of the ticket's required skills the candidate holds,
///                   weighted by proficiency (Expert counts more than Beginner).
///                   A ticket with no required skills yields a neutral full match.
///  - Capacity:      remaining sprint capacity as a fraction of total capacity.
///  - BandLevel:     seniority normalized to 0..1 (Junior=0 .. Principal=1).
///
/// Candidates whose remaining capacity cannot fit the ticket are marked ineligible.
/// The engine recommends the best eligible candidate; if none are eligible it falls
/// back to the best-scoring candidate overall (so a ticket always gets an owner).
/// </summary>
public sealed class AssignmentEngine : IAssignmentEngine
{
    public const double SkillWeight = 0.50;
    public const double CapacityWeight = 0.30;
    public const double BandWeight = 0.20;

    private const double MaxProficiency = (double)Proficiency.Expert;   // 4
    private const double MaxBand = (double)BandLevel.Principal;          // 5

    public AssignmentResult Evaluate(TicketAssignmentContext ticket, IReadOnlyCollection<CandidateProfile> candidates)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(candidates);

        var scored = candidates.Select(c => Score(ticket, c)).ToList();

        // Eligible candidates can fit the ticket within their remaining capacity.
        var anyEligible = scored.Any(s => s.IsEligible);

        var ranked = scored
            .OrderByDescending(s => anyEligible ? s.IsEligible : true)            // eligible first (when any exist)
            .ThenByDescending(s => s.Total)
            .ThenByDescending(s => s.SkillScore)
            .ThenByDescending(s => s.RemainingCapacity)
            .ThenBy(s => s.UserId)                                                 // stable, deterministic tie-break
            .ToList();

        return new AssignmentResult { RankedCandidates = ranked };
    }

    private static CandidateScore Score(TicketAssignmentContext ticket, CandidateProfile candidate)
    {
        var skill = ComputeSkillScore(ticket.RequiredSkillIds, candidate.Skills);
        var capacity = ComputeCapacityScore(candidate);
        var band = ComputeBandScore(candidate.Band);

        var total = (SkillWeight * skill + CapacityWeight * capacity + BandWeight * band) * 100.0;
        var isEligible = candidate.RemainingCapacity >= ticket.StoryPoints && candidate.RemainingCapacity > 0;

        return new CandidateScore
        {
            UserId = candidate.UserId,
            Name = candidate.Name,
            Total = Math.Round(total, 2),
            SkillScore = Math.Round(skill, 4),
            CapacityScore = Math.Round(capacity, 4),
            BandScore = Math.Round(band, 4),
            RemainingCapacity = candidate.RemainingCapacity,
            IsEligible = isEligible,
            Reason = BuildReason(skill, capacity, band, isEligible, candidate, ticket)
        };
    }

    private static double ComputeSkillScore(IReadOnlyCollection<Guid> requiredSkillIds, IReadOnlyDictionary<Guid, Proficiency> skills)
    {
        if (requiredSkillIds.Count == 0)
        {
            return 1.0; // no specific skills required -> any candidate fully matches
        }

        double sum = 0;
        foreach (var skillId in requiredSkillIds)
        {
            if (skills.TryGetValue(skillId, out var proficiency))
            {
                sum += (double)proficiency / MaxProficiency;
            }
        }

        return sum / requiredSkillIds.Count;
    }

    private static double ComputeCapacityScore(CandidateProfile candidate)
    {
        if (candidate.CapacityPerSprint <= 0)
        {
            return 0;
        }

        var ratio = (double)candidate.RemainingCapacity / candidate.CapacityPerSprint;
        return Math.Clamp(ratio, 0, 1);
    }

    private static double ComputeBandScore(BandLevel band)
    {
        return Math.Clamp(((double)band - 1) / (MaxBand - 1), 0, 1);
    }

    private static string BuildReason(double skill, double capacity, double band, bool eligible, CandidateProfile candidate, TicketAssignmentContext ticket)
    {
        var ci = CultureInfo.InvariantCulture;
        var eligibility = eligible
            ? "fits remaining capacity"
            : $"insufficient capacity ({candidate.RemainingCapacity} left for {ticket.StoryPoints} SP)";

        return string.Format(
            ci,
            "skill {0:P0}, capacity {1:P0}, band {2:P0} ({3})",
            skill, capacity, band, eligibility);
    }
}
