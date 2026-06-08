using AiSprintManager.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse> OkResponse(string? message = null) =>
        Ok(ApiResponse.Ok(message));
}
