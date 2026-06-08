namespace AiSprintManager.Application.Features.Requirements;

public record RequirementDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string Description,
    Guid CreatedBy,
    string? CreatedByName,
    DateTime CreatedAt,
    int TicketCount);
