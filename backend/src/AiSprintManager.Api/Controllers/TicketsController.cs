using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Tickets;
using AiSprintManager.Application.Features.Tickets.Commands;
using AiSprintManager.Application.Features.Tickets.Queries;
using AiSprintManager.Domain.Enums;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class TicketsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TicketSummaryDto>>>> GetAll(
        [FromQuery] Guid? projectId,
        [FromQuery] Guid? sprintId,
        [FromQuery] Guid? assignedTo,
        [FromQuery] TicketStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetTicketsQuery(projectId, sprintId, assignedTo, status), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TicketDetailDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetTicketByIdQuery(id), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IdResponse>>> Create([FromBody] CreateTicketCommand command, CancellationToken cancellationToken)
    {
        var id = await Mediator.Send(command, cancellationToken);
        return OkResponse(new IdResponse(id), "Ticket created.");
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Update(Guid id, [FromBody] UpdateTicketRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new UpdateTicketCommand(id, request.Title, request.Description, request.StoryPoints, request.Priority, request.DueDate, request.RequiredSkills), cancellationToken);
        return OkResponse("Ticket updated.");
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApiResponse>> UpdateStatus(Guid id, [FromBody] UpdateTicketStatusRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new UpdateTicketStatusCommand(id, request.Status), cancellationToken);
        return OkResponse("Ticket status updated.");
    }

    [HttpPost("{id:guid}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> Assign(Guid id, [FromBody] AssignTicketRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new AssignTicketCommand(id, request.UserId), cancellationToken);
        return OkResponse("Ticket assigned.");
    }

    [HttpPost("{id:guid}/auto-assign")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<AssignmentScoreDto>>> AutoAssign(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new AutoAssignTicketCommand(id), cancellationToken);
        return OkResponse(result, "Ticket auto-assigned.");
    }

    [HttpGet("{id:guid}/assignment-preview")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AssignmentScoreDto>>>> PreviewAssignment(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new PreviewAssignmentQuery(id), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("{id:guid}/dependencies")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse>> AddDependency(Guid id, [FromBody] AddDependencyRequest request, CancellationToken cancellationToken)
    {
        await Mediator.Send(new AddTicketDependencyCommand(id, request.DependsOnTicketId), cancellationToken);
        return OkResponse("Dependency added.");
    }
}

public record UpdateTicketRequest(string? Title, string? Description, int? StoryPoints, Priority? Priority, DateTime? DueDate, IReadOnlyList<string>? RequiredSkills);
public record UpdateTicketStatusRequest(TicketStatus Status);
public record AssignTicketRequest(Guid UserId);
public record AddDependencyRequest(Guid DependsOnTicketId);
