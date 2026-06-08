using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Projects;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize]
public class ProjectsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProjectDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProjectsQuery(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Create([FromBody] CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var project = await Mediator.Send(command, cancellationToken);
        return OkResponse(project, "Project created.");
    }
}
