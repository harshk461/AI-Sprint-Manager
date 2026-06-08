using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Skills;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class SkillsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SkillDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetSkillsQuery(), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<SkillDto>>> Create([FromBody] CreateSkillCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return OkResponse(result, "Skill created.");
    }
}
