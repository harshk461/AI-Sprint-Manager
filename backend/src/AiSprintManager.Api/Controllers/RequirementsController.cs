using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Requirements;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class RequirementsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RequirementDto>>>> GetByProject([FromQuery] Guid projectId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetRequirementsQuery(projectId), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<IdResponse>>> Create([FromBody] CreateRequirementCommand command, CancellationToken cancellationToken)
    {
        var id = await Mediator.Send(command, cancellationToken);
        return OkResponse(new IdResponse(id), "Requirement created.");
    }

    [HttpPost("{id:guid}/generate-tickets")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GenerateTicketsResult>>> GenerateTickets(Guid id, [FromQuery] bool autoAssign = true, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(new GenerateTicketsFromRequirementCommand(id, autoAssign), cancellationToken);
        return OkResponse(result, $"{result.Created} tickets generated.");
    }
}
