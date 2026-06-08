namespace AiSprintManager.Application.Ai;

/// <summary>
/// A single ticket draft produced by the AI breakdown of a requirement.
/// Mirrors the strict JSON contract the model is instructed to return.
/// </summary>
public class AiTicketDraft
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StoryPoints { get; set; }
    public string Priority { get; set; } = "Medium";
    public List<string> RequiredSkills { get; set; } = new();
    public List<string> AcceptanceCriteria { get; set; } = new();
    public List<string> DefinitionOfDone { get; set; } = new();
}
