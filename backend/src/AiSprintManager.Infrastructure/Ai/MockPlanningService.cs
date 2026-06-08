using AiSprintManager.Application.Ai;

namespace AiSprintManager.Infrastructure.Ai;

/// <summary>
/// Deterministic offline fallback used when no Gemini API key is configured.
/// Produces a predictable set of tickets for any authentication-related requirement.
/// </summary>
public class MockPlanningService : IAiPlanningService
{
    public Task<IReadOnlyList<AiTicketDraft>> BreakdownRequirementAsync(RequirementContext context, CancellationToken cancellationToken = default)
    {
        var text = $"{context.Title} {context.Description}".ToLowerInvariant();
        var isAuth = text.Contains("auth") || text.Contains("login") || text.Contains("jwt") || text.Contains("password");

        IReadOnlyList<AiTicketDraft> drafts = isAuth
            ? AuthTickets()
            : GenericTickets(context.Title);

        return Task.FromResult(drafts);
    }

    private static IReadOnlyList<AiTicketDraft> AuthTickets() =>
    [
        new()
        {
            Title = "Create User Entity and Migrations",
            Description = "Define the User entity, configure EF Core mappings, and generate database migrations.",
            StoryPoints = 3,
            Priority = "High",
            RequiredSkills = ["Backend", "Database"],
            AcceptanceCriteria =
            [
                "User entity includes email, password hash, and role fields",
                "Unique index on email is enforced",
                "Migration applies cleanly on PostgreSQL"
            ],
            DefinitionOfDone =
            [
                "Migration reviewed and applied in dev",
                "Entity configuration covered by integration test"
            ]
        },
        new()
        {
            Title = "Implement JWT Authentication",
            Description = "Add access/refresh token generation, validation middleware, and login endpoint.",
            StoryPoints = 5,
            Priority = "High",
            RequiredSkills = ["Backend"],
            AcceptanceCriteria =
            [
                "Login returns access and refresh tokens",
                "Protected endpoints reject invalid tokens",
                "Refresh token rotation is supported"
            ],
            DefinitionOfDone =
            [
                "Auth flow documented in README",
                "Integration tests cover login and refresh"
            ]
        },
        new()
        {
            Title = "Build Login and Registration APIs",
            Description = "Expose register, login, and refresh endpoints with FluentValidation.",
            StoryPoints = 3,
            Priority = "High",
            RequiredSkills = ["Backend", "Testing"],
            AcceptanceCriteria =
            [
                "Register rejects duplicate emails",
                "Login returns standardized error on bad credentials",
                "Validation errors use the global error envelope"
            ],
            DefinitionOfDone = ["Swagger documents all auth endpoints"]
        },
        new()
        {
            Title = "Add Forgot Password Flow",
            Description = "Implement password reset token generation and reset endpoint.",
            StoryPoints = 5,
            Priority = "Medium",
            RequiredSkills = ["Backend", "Frontend"],
            AcceptanceCriteria =
            [
                "Reset token expires after configured TTL",
                "Password reset invalidates existing refresh tokens",
                "Email dispatch is abstracted behind an interface"
            ],
            DefinitionOfDone = ["Manual test plan executed in staging"]
        }
    ];

    private static IReadOnlyList<AiTicketDraft> GenericTickets(string title) =>
    [
        new()
        {
            Title = $"Analyze: {title}",
            Description = "Review the requirement, identify risks, and produce a technical approach.",
            StoryPoints = 2,
            Priority = "Medium",
            RequiredSkills = ["Backend"],
            AcceptanceCriteria = ["Approach document reviewed by tech lead"],
            DefinitionOfDone = ["Approach linked in the ticket"]
        },
        new()
        {
            Title = $"Implement core: {title}",
            Description = "Build the primary feature implementation.",
            StoryPoints = 5,
            Priority = "High",
            RequiredSkills = ["Backend", "Frontend"],
            AcceptanceCriteria = ["Happy path works end-to-end", "Edge cases handled"],
            DefinitionOfDone = ["Code reviewed and merged"]
        },
        new()
        {
            Title = $"Test and document: {title}",
            Description = "Add automated tests and update documentation.",
            StoryPoints = 3,
            Priority = "Medium",
            RequiredSkills = ["Testing"],
            AcceptanceCriteria = ["Unit tests added", "README updated"],
            DefinitionOfDone = ["CI pipeline green"]
        }
    ];
}
