namespace AiSprintManager.Application.Common.Exceptions;

/// <summary>Base type for all application-level exceptions handled by the global middleware.</summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

/// <summary>Thrown when FluentValidation fails. Carries field-level errors.</summary>
public class ValidationException : AppException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string name, object key)
        : base($"{name} with id '{key}' was not found.") { }

    public NotFoundException(string message) : base(message) { }
}

/// <summary>Thrown when the caller is authenticated but not permitted to perform the action.</summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You are not allowed to perform this action.") : base(message) { }
}

/// <summary>Thrown on authentication failures (bad credentials, invalid/expired tokens).</summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Authentication failed.") : base(message) { }
}

/// <summary>Thrown when a domain/business invariant is violated (e.g. starting a blocked ticket).</summary>
public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Thrown when the AI service returns output that cannot be parsed/validated.</summary>
public class AiPlanningException : AppException
{
    public AiPlanningException(string message) : base(message) { }
}
