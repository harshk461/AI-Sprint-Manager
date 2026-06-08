using AiSprintManager.Application.Features.Tickets;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Sprints;

public record SprintDto(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    SprintStatus Status,
    int TicketCount,
    int TotalStoryPoints,
    int CompletedStoryPoints);

public record SprintColumnDto(TicketStatus Status, IReadOnlyList<TicketSummaryDto> Tickets);

public record SprintProgressDto(
    int TotalStoryPoints,
    int CompletedStoryPoints,
    int RemainingStoryPoints,
    int TotalTickets,
    int CompletedTickets,
    double CompletionPercentage);

public record SprintBoardDto(
    Guid Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    SprintStatus Status,
    SprintProgressDto Progress,
    IReadOnlyList<SprintColumnDto> Columns);
