using Microsoft.Extensions.Configuration;

namespace AiSprintManager.Api;

/// <summary>
/// Loads backend/.env in Development and maps shorthand variable names to ASP.NET Core config keys.
/// </summary>
public static class EnvConfiguration
{
    private static readonly (string From, string To)[] EnvAliases =
    [
        ("JWT_SECRET", "Jwt__Secret"),
        ("GEMINI_API_KEY", "Gemini__ApiKey"),
        ("POSTGRES_CONNECTION", "ConnectionStrings__DefaultConnection"),
        ("REDIS_CONNECTION", "ConnectionStrings__Redis"),
    ];

    public static void LoadDevelopmentEnvFile()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        if (!string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        DotNetEnv.Env.TraversePath().Load();

        foreach (var (from, to) in EnvAliases)
        {
            var value = Environment.GetEnvironmentVariable(from);
            if (!string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(to)))
            {
                Environment.SetEnvironmentVariable(to, value);
            }
        }
    }

    public static void ValidateRequiredSecrets(IConfiguration configuration, bool isTesting)
    {
        if (isTesting)
        {
            return;
        }

        var jwtSecret = configuration["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Secret is missing or too short. Set Jwt__Secret (or JWT_SECRET) in backend/.env — see .env.example.");
        }

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not set. Set ConnectionStrings__DefaultConnection (or POSTGRES_CONNECTION) in backend/.env — see .env.example.");
        }
    }
}
