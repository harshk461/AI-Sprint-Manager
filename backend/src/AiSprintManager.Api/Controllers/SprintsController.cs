using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Sprints;
using AiSprintManager.Application.Features.Sprints.Commands;
using AiSprintManager.Application.Features.Sprints.Queries;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class SprintsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SprintDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetSprintsQuery(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}/board")]
    public async Task<ActionResult<ApiResponse<SprintBoardDto>>> GetBoard(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetSprintBoardQuery(id), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IdResponse>>> Create([FromBody] CreateSprintCommand command, CancellationToken cancellationToken)
    {
        var id = await Mediator.Send(command, cancellationToken);
        return OkResponse(new IdResponse(id), "Sprint created.");
    }

    [HttpPost("{id:guid}/tickets")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> AddTicket(Guid id, [FromBody] AddTicketRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new AddTicketToSprintCommand(id, request.TicketId), cancellationToken);
        return OkResponse("Ticket added to sprint.");
    }

    [HttpPost("{id:guid}/start")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Start(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new StartSprintCommand(id), cancellationToken);
        return OkResponse("Sprint started.");
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Complete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new CompleteSprintCommand(id), cancellationToken);
        return OkResponse("Sprint completed.");
    }
}

public record AddTicketRequest(Guid TicketId);
