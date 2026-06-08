using AiSprintManager.Application.Assignment;
using AiSprintManager.Domain.Enums;
using FluentAssertions;

namespace AiSprintManager.UnitTests.Assignment;

public class AssignmentEngineTests
{
    private readonly AssignmentEngine _engine = new();

    private static readonly Guid Backend = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Frontend = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Database = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public void Evaluate_PrefersCandidateWithBetterSkillMatch()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 5,
            RequiredSkillIds = [Backend, Database]
        };

        var alice = Candidate("Alice", Backend: Proficiency.Expert, Database: Proficiency.Advanced, capacity: 15, active: 0, band: BandLevel.Senior);
        var bob = Candidate("Bob", Backend: Proficiency.Beginner, capacity: 15, active: 0, band: BandLevel.Senior);

        var result = _engine.Evaluate(ticket, [alice, bob]);

        result.Recommended!.UserId.Should().Be(alice.UserId);
        result.Recommended.SkillScore.Should().BeGreaterThan(result.RankedCandidates[1].SkillScore);
    }

    [Fact]
    public void Evaluate_PrefersCandidateWithMoreAvailableCapacity()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 3,
            RequiredSkillIds = [Backend]
        };

        var alice = Candidate("Alice", Backend: Proficiency.Advanced, capacity: 15, active: 12, band: BandLevel.Senior);
        var bob = Candidate("Bob", Backend: Proficiency.Advanced, capacity: 15, active: 2, band: BandLevel.Senior);

        var result = _engine.Evaluate(ticket, [alice, bob]);

        result.Recommended!.UserId.Should().Be(bob.UserId);
    }

    [Fact]
    public void Evaluate_BandLevelContributesToScore()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 3,
            RequiredSkillIds = [Backend]
        };

        var junior = Candidate("Junior", Backend: Proficiency.Advanced, capacity: 15, active: 0, band: BandLevel.Junior);
        var lead = Candidate("Lead", Backend: Proficiency.Advanced, capacity: 15, active: 0, band: BandLevel.Lead);

        var result = _engine.Evaluate(ticket, [junior, lead]);

        result.Recommended!.UserId.Should().Be(lead.UserId);
        result.Recommended.BandScore.Should().BeGreaterThan(result.RankedCandidates[1].BandScore);
    }

    [Fact]
    public void Evaluate_MarksOverloadedCandidatesIneligible()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 5,
            RequiredSkillIds = [Backend]
        };

        var overloaded = Candidate("Overloaded", Backend: Proficiency.Expert, capacity: 10, active: 10, band: BandLevel.Senior);
        var available = Candidate("Available", Backend: Proficiency.Intermediate, capacity: 15, active: 0, band: BandLevel.Mid);

        var result = _engine.Evaluate(ticket, [overloaded, available]);

        result.RankedCandidates.First(c => c.UserId == overloaded.UserId).IsEligible.Should().BeFalse();
        result.Recommended!.UserId.Should().Be(available.UserId);
    }

    [Fact]
    public void Evaluate_FallsBackToBestScorerWhenAllOverloaded()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 8,
            RequiredSkillIds = [Backend]
        };

        var alice = Candidate("Alice", Backend: Proficiency.Expert, capacity: 5, active: 5, band: BandLevel.Senior);
        var bob = Candidate("Bob", Backend: Proficiency.Beginner, capacity: 5, active: 5, band: BandLevel.Junior);

        var result = _engine.Evaluate(ticket, [alice, bob]);

        result.RankedCandidates.Should().AllSatisfy(c => c.IsEligible.Should().BeFalse());
        result.Recommended!.UserId.Should().Be(alice.UserId);
    }

    [Fact]
    public void Evaluate_NoRequiredSkills_GivesNeutralSkillMatch()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 3,
            RequiredSkillIds = []
        };

        var candidate = Candidate("Anyone", capacity: 10, active: 0, band: BandLevel.Mid);
        var result = _engine.Evaluate(ticket, [candidate]);

        result.Recommended!.SkillScore.Should().Be(1.0);
    }

    [Fact]
    public void Evaluate_TieBreaksByUserIdForDeterminism()
    {
        var ticket = new TicketAssignmentContext
        {
            TicketId = Guid.NewGuid(),
            StoryPoints = 3,
            RequiredSkillIds = [Backend]
        };

        var id1 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var id2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        var a = new CandidateProfile
        {
            UserId = id2,
            Name = "B",
            Band = BandLevel.Mid,
            CapacityPerSprint = 10,
            ActiveStoryPoints = 0,
            Skills = new Dictionary<Guid, Proficiency> { [Backend] = Proficiency.Advanced }
        };

        var b = new CandidateProfile
        {
            UserId = id1,
            Name = "A",
            Band = BandLevel.Mid,
            CapacityPerSprint = 10,
            ActiveStoryPoints = 0,
            Skills = new Dictionary<Guid, Proficiency> { [Backend] = Proficiency.Advanced }
        };

        var result = _engine.Evaluate(ticket, [a, b]);

        result.Recommended!.UserId.Should().Be(id1);
    }

    [Theory]
    [InlineData(0.50, 0.30, 0.20)]
    public void Evaluate_UsesExpectedWeights(double skill, double capacity, double band)
    {
        AssignmentEngine.SkillWeight.Should().Be(skill);
        AssignmentEngine.CapacityWeight.Should().Be(capacity);
        AssignmentEngine.BandWeight.Should().Be(band);
        (skill + capacity + band).Should().Be(1.0);
    }

    private static CandidateProfile Candidate(
        string name,
        Proficiency Backend = Proficiency.Intermediate,
        Proficiency? Database = null,
        Proficiency? Frontend = null,
        int capacity = 10,
        int active = 0,
        BandLevel band = BandLevel.Mid)
    {
        var skills = new Dictionary<Guid, Proficiency> { [AssignmentEngineTests.Backend] = Backend };
        if (Database is not null) skills[AssignmentEngineTests.Database] = Database.Value;
        if (Frontend is not null) skills[AssignmentEngineTests.Frontend] = Frontend.Value;

        return new CandidateProfile
        {
            UserId = Guid.NewGuid(),
            Name = name,
            Band = band,
            CapacityPerSprint = capacity,
            ActiveStoryPoints = active,
            Skills = skills
        };
    }
}
