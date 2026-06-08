using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Application.Features.Users;

public record UserSkillDto(Guid SkillId, string SkillName, Proficiency Proficiency);

public record UserDto(
    Guid Id,
    string Name,
    string Email,
    Role Role,
    BandLevel BandLevel,
    int CapacityPerSprint,
    IReadOnlyList<UserSkillDto> Skills);

public record UserSkillInput(Guid SkillId, Proficiency Proficiency);
