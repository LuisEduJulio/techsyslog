using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Application.Addresses.GetAddressByCep;
using Techsyslog.Application.Addresses.ValidateDeliveryAddress;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Requests;
using Techsyslog.Domain.Common;

namespace Techsyslog.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class AddressesController(IMediator mediator) : ControllerBase
{
    [HttpGet("cep/{zipCode}")]
    public async Task<ActionResult<Result<CepAddressResponseDto>>> GetByCep(string zipCode, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAddressByCepQuery(zipCode), ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("validate")]
    public async Task<ActionResult<Result<DeliveryAddressDto>>> Validate(
        [FromBody] DeliveryAddressRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new ValidateDeliveryAddressCommand(
                request.ZipCode,
                request.Street,
                request.Number,
                request.Neighborhood,
                request.City,
                request.State),
            ct);

        return result.Success ? Ok(result) : BadRequest(result);
    }
}
