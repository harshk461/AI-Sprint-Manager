namespace AiSprintManager.Infrastructure.Identity;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "AiSprintManager";
    public string Audience { get; set; } = "AiSprintManagerClient";

    /// <summary>Symmetric signing key. Must be at least 32 chars in production.</summary>
    public string Secret { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 30;
    public int RefreshTokenDays { get; set; } = 7;
}
