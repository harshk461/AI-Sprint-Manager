using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Comments;
using AiSprintManager.Application.Features.Tickets;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/tickets/{ticketId:guid}/comments")]
public class CommentsController : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TicketCommentDto>>> Add(Guid ticketId, [FromBody] AddCommentRequest request, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new AddCommentCommand(ticketId, request.Content), cancellationToken);
        return OkResponse(result, "Comment added.");
    }
}

public record AddCommentRequest(string Content);
