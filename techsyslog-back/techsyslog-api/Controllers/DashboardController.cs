using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Api.Middleware;
using Techsyslog.Application.Dashboard.GetDashboardSummary;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class DashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<Result<DashboardSummaryDto>>> GetSummary(CancellationToken ct)
        => Ok(await mediator.Send(new GetDashboardSummaryQuery(User.GetUserId()), ct));
}
