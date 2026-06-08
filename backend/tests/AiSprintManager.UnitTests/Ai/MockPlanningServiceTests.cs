using AiSprintManager.Application.Ai;
using AiSprintManager.Infrastructure.Ai;
using FluentAssertions;

namespace AiSprintManager.UnitTests.Ai;

public class MockPlanningServiceTests
{
    private readonly MockPlanningService _service = new();

    [Fact]
    public async Task BreakdownRequirementAsync_ReturnsAuthTickets_ForAuthRequirement()
    {
        var context = new RequirementContext(
            "Authentication System",
            "Build complete authentication system with email login, Google OAuth, JWT and forgot password.",
            ["Backend", "Frontend", "Database"]);

        var drafts = await _service.BreakdownRequirementAsync(context);

        drafts.Should().NotBeEmpty();
        drafts.Should().AllSatisfy(d =>
        {
            d.Title.Should().NotBeNullOrWhiteSpace();
            d.StoryPoints.Should().BeInRange(1, 13);
            d.RequiredSkills.Should().NotBeEmpty();
            d.AcceptanceCriteria.Should().NotBeEmpty();
            d.DefinitionOfDone.Should().NotBeEmpty();
        });
    }

    [Fact]
    public async Task BreakdownRequirementAsync_ReturnsGenericTickets_ForNonAuthRequirement()
    {
        var context = new RequirementContext("Reporting Dashboard", "Build analytics dashboard with charts.", ["Frontend"]);

        var drafts = await _service.BreakdownRequirementAsync(context);

        drafts.Should().HaveCount(3);
        drafts[0].Title.Should().Contain("Analyze");
    }
}
