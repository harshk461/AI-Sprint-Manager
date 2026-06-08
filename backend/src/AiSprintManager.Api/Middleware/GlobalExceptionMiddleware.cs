using System.Net;
using System.Text.Json;
using AiSprintManager.Api.Models;
using AiSprintManager.Application.Common.Exceptions;

namespace AiSprintManager.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ValidationException vex => (HttpStatusCode.BadRequest, BuildValidationResponse(vex)),
            NotFoundException nf => (HttpStatusCode.NotFound, ApiResponse.Fail(nf.Message)),
            UnauthorizedException ue => (HttpStatusCode.Unauthorized, ApiResponse.Fail(ue.Message)),
            ForbiddenException fe => (HttpStatusCode.Forbidden, ApiResponse.Fail(fe.Message)),
            BusinessRuleException bre => (HttpStatusCode.Conflict, ApiResponse.Fail(bre.Message)),
            AiPlanningException ape => (HttpStatusCode.BadGateway, ApiResponse.Fail(ape.Message)),
            _ => (HttpStatusCode.InternalServerError, ApiResponse.Fail("An unexpected error occurred."))
        };

        if ((int)statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
        }
        else if (exception is UnauthorizedException)
        {
            _logger.LogWarning("Authentication failure: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning(exception, "Request failed: {Message}", exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private static ApiResponse BuildValidationResponse(ValidationException ex)
    {
        var errors = ex.Errors.SelectMany(kv => kv.Value).ToArray();
        return ApiResponse.Fail(ex.Message, errors);
    }
}
