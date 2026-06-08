namespace AiSprintManager.Application.Common.Models;

/// <summary>
/// Lightweight result wrapper used by handlers that need to signal success/failure
/// without throwing. Most write handlers throw typed exceptions instead; this is used
/// where a non-exceptional failure is part of normal flow.
/// </summary>
public class Result
{
    public bool Succeeded { get; init; }
    public string? Message { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public static Result Success(string? message = null) => new() { Succeeded = true, Message = message };

    public static Result Failure(string message, IEnumerable<string>? errors = null) =>
        new() { Succeeded = false, Message = message, Errors = errors?.ToArray() ?? Array.Empty<string>() };
}

public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data, string? message = null) =>
        new() { Succeeded = true, Data = data, Message = message };

    public static new Result<T> Failure(string message, IEnumerable<string>? errors = null) =>
        new() { Succeeded = false, Message = message, Errors = errors?.ToArray() ?? Array.Empty<string>() };
}
