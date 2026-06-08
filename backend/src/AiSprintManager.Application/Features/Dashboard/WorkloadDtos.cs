using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Dashboard;

public record UserWorkloadDto(
    Guid UserId,
    string Name,
    BandLevel BandLevel,
    int CapacityPerSprint,
    int ActiveStoryPoints,
    int ActiveTicketCount,
    double UtilizationPercentage,
    bool IsOverloaded,
    bool IsUnderutilized);

public record WorkloadDashboardDto(
    int TotalMembers,
    int OverloadedCount,
    int UnderutilizedCount,
    double AverageUtilization,
    IReadOnlyList<UserWorkloadDto> Members);
