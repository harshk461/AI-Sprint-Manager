using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Tickets;

public record TicketSummaryDto(
    Guid Id,
    Guid ProjectId,
    Guid? RequirementId,
    Guid? SprintId,
    string Title,
    int StoryPoints,
    Priority Priority,
    TicketStatus Status,
    Guid? AssignedTo,
    string? AssigneeName,
    DateTime? DueDate,
    IReadOnlyList<string> RequiredSkills,
    bool HasUnmetDependencies,
    DateTime CreatedAt);

public record TicketDependencyDto(Guid DependencyId, Guid DependsOnTicketId, string Title, TicketStatus Status);

public record AcceptanceCriterionDto(Guid Id, string Text, AcceptanceCriterionKind Kind);

public record TicketCommentDto(Guid Id, Guid UserId, string UserName, string Content, DateTime CreatedAt);

public record TicketActivityDto(Guid Id, TicketActivityType Type, string Description, string? UserName, DateTime CreatedAt);

public record TicketDetailDto(
    Guid Id,
    Guid ProjectId,
    Guid? RequirementId,
    Guid? SprintId,
    string Title,
    string Description,
    int StoryPoints,
    Priority Priority,
    TicketStatus Status,
    Guid? AssignedTo,
    string? AssigneeName,
    DateTime? DueDate,
    DateTime CreatedAt,
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<AcceptanceCriterionDto> AcceptanceCriteria,
    IReadOnlyList<TicketDependencyDto> Dependencies,
    IReadOnlyList<TicketCommentDto> Comments,
    IReadOnlyList<TicketActivityDto> Activities);
