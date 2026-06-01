using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Api.Middleware;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Notifications.GetNotifications;
using Techsyslog.Application.Notifications.MarkAsRead;
using Techsyslog.Domain.Common;

namespace Techsyslog.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class NotificationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<NotificationResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IReadOnlyList<NotificationResponseDto>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNotificationsQuery(User.GetUserId()), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<bool>>> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new MarkNotificationAsReadCommand(User.GetUserId(), id),
            cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}