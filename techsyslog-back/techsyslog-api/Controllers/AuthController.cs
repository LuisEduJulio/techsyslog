using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Application.Auth.Login;
using Techsyslog.Application.Auth.RegisterUser;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Requests;
using Techsyslog.Domain.Common;

namespace Techsyslog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(Result<UserResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<UserResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<UserResponseDto>>> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RegisterUserCommand(request.Name, request.Email, request.Password),
            cancellationToken);

        if (!result.Success || result.Data is null)
            return BadRequest(result);

        return Created(string.Empty, result);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(Result<AuthTokenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<AuthTokenDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<AuthTokenDto>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}