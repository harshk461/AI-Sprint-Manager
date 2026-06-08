using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AiSprintManager.Application.Ai;
using AiSprintManager.Application.Common.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AiSprintManager.Infrastructure.Ai;

public class GeminiPlanningService : IAiPlanningService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;
    private readonly ILogger<GeminiPlanningService> _logger;

    public GeminiPlanningService(HttpClient httpClient, IOptions<GeminiOptions> options, ILogger<GeminiPlanningService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AiTicketDraft>> BreakdownRequirementAsync(RequirementContext context, CancellationToken cancellationToken = default)
    {
        var prompt = BuildPrompt(context);
        var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.Model}:generateContent?key={_options.ApiKey}";

        var payload = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            },
            generationConfig = new
            {
                temperature = 0.2,
                responseMimeType = "application/json"
            }
        };

        using var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Gemini API error {StatusCode}: {Body}", (int)response.StatusCode, body);
            throw new AiPlanningException("The AI planning service returned an error.");
        }

        var json = ExtractJson(body);
        var drafts = JsonSerializer.Deserialize<List<AiTicketDraft>>(json, JsonOptions);

        if (drafts is null || drafts.Count == 0)
        {
            throw new AiPlanningException("The AI returned an empty ticket list.");
        }

        return drafts;
    }

    private static string BuildPrompt(RequirementContext context)
    {
        var skills = context.KnownSkills.Count > 0
            ? string.Join(", ", context.KnownSkills)
            : "Backend, Frontend, Database, DevOps, AI, Testing";

        var sb = new StringBuilder();
        sb.AppendLine("You are a senior engineering manager. Break the following requirement into actionable engineering tickets.");
        sb.AppendLine("Return STRICT JSON only — a JSON array. No markdown, no commentary.");
        sb.AppendLine();
        sb.AppendLine("Each ticket object must have:");
        sb.AppendLine("- title (string)");
        sb.AppendLine("- description (string)");
        sb.AppendLine("- storyPoints (integer 1-13)");
        sb.AppendLine("- priority (Low|Medium|High|Critical)");
        sb.AppendLine($"- requiredSkills (string array, prefer: {skills})");
        sb.AppendLine("- acceptanceCriteria (string array)");
        sb.AppendLine("- definitionOfDone (string array)");
        sb.AppendLine();
        sb.AppendLine($"Title: {context.Title}");
        sb.AppendLine($"Description: {context.Description}");
        return sb.ToString();
    }

    private static string ExtractJson(string geminiResponse)
    {
        using var doc = JsonDocument.Parse(geminiResponse);
        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new AiPlanningException("The AI response did not contain text content.");
        }

        text = text.Trim();
        if (text.StartsWith("```"))
        {
            var start = text.IndexOf('\n') + 1;
            var end = text.LastIndexOf("```", StringComparison.Ordinal);
            if (end > start)
            {
                text = text[start..end].Trim();
            }
        }

        return text;
    }
}
