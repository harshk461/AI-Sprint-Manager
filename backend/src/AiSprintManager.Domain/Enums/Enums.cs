namespace AiSprintManager.Domain.Enums;

public enum Role
{
    Admin = 1,
    TeamMember = 2
}

/// <summary>
/// Seniority band. Numeric value is used directly by the assignment engine
/// to weight the band-level component of a candidate's score.
/// </summary>
public enum BandLevel
{
    Junior = 1,
    Mid = 2,
    Senior = 3,
    Lead = 4,
    Principal = 5
}

/// <summary>
/// Skill proficiency. Numeric value feeds the skill-match score.
/// </summary>
public enum Proficiency
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
    Expert = 4
}

public enum ProjectStatus
{
    Active = 1,
    OnHold = 2,
    Completed = 3,
    Archived = 4
}

public enum TicketStatus
{
    Backlog = 1,
    Todo = 2,
    InProgress = 3,
    Review = 4,
    Done = 5,
    Blocked = 6
}

public enum Priority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum SprintStatus
{
    Planned = 1,
    Active = 2,
    Completed = 3
}

public enum NotificationType
{
    TicketAssigned = 1,
    TicketStatusChanged = 2,
    CommentAdded = 3,
    SprintStarted = 4
}

public enum AcceptanceCriterionKind
{
    AcceptanceCriteria = 1,
    DefinitionOfDone = 2
}

public enum TicketActivityType
{
    Created = 1,
    StatusChanged = 2,
    Assigned = 3,
    CommentAdded = 4,
    DependencyAdded = 5,
    Updated = 6,
    AddedToSprint = 7
}
