using AiSprintManager.Api.Models;
using AiSprintManager.Application.Features.Dashboard;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiSprintManager.Api.Controllers;

[ApiVersion("1.0")]
[Authorize(Roles = "Admin")]
public class DashboardController : ApiControllerBase
{
    [HttpGet("workload")]
    public async Task<ActionResult<ApiResponse<WorkloadDashboardDto>>> GetWorkload(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetWorkloadDashboardQuery(), cancellationToken);
        return OkResponse(result);
    }
}
