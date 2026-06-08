using AiSprintManager.Domain.Common;
using AiSprintManager.Domain.Enums;

namespace AiSprintManager.Domain.Entities;

public class User : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Role Role { get; set; } = Role.TeamMember;
    public BandLevel BandLevel { get; set; } = BandLevel.Mid;

    /// <summary>Story points the user can take on within a single sprint.</summary>
    public int CapacityPerSprint { get; set; } = 10;

    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
}
