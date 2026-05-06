using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Queries;

namespace ReportService.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
[Produces("application/json")]
public class DashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet("stats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats(
        [FromQuery] int daysBack = 30,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetDashboardStatsQuery(daysBack), ct);
        return Ok(result);
    }
}
