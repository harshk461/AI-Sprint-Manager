using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Projects;

public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    ProjectStatus Status,
    DateTime CreatedAt,
    int RequirementCount,
    int TicketCount);
