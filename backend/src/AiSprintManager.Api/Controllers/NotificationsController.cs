using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Notifications;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class NotificationsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<NotificationDto>>>> GetAll([FromQuery] bool unreadOnly = false, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GetNotificationsQuery(unreadOnly), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("{id:guid}/read")]
    public async Task<ActionResult<ApiResponse>> MarkRead(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new MarkNotificationReadCommand(id), cancellationToken);
        return OkResponse("Notification marked as read.");
    }

    [HttpPost("read-all")]
    public async Task<ActionResult<ApiResponse>> MarkAllRead(CancellationToken cancellationToken)
    {
        await Mediator.Send(new MarkNotificationReadCommand(null), cancellationToken);
        return OkResponse("All notifications marked as read.");
    }
}
