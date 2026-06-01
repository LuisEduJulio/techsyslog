using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Api.Middleware;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Application.Orders.GetAllOrders;
using Techsyslog.Application.Orders.GetOrderById;
using Techsyslog.Application.Orders.ListOrdersForDeliverySelect;
using Techsyslog.Application.Orders.RegisterDelivery;
using Techsyslog.Application.Orders.RejectOrder;
using Techsyslog.Application.Orders.SearchOrders;
using Techsyslog.Application.Orders.StartAttendance;
using Techsyslog.Application.Orders.UpdateOrder;
using Techsyslog.Application.Requests;
using Techsyslog.Domain.Common;

namespace Techsyslog.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<OrderResponseDto>>>> GetAll(CancellationToken ct)
        => Ok(await mediator.Send(new GetAllOrdersQuery(), ct));

    [HttpGet("search")]
    public async Task<ActionResult<Result<PagedResultDto<OrderResponseDto>>>> Search(
        [FromQuery] string? q, [FromQuery] int skip = 0, [FromQuery] int take = 25, CancellationToken ct = default)
        => Ok(await mediator.Send(new SearchOrdersQuery(q, skip, take), ct));

    [HttpGet("delivery-select")]
    public async Task<ActionResult<Result<PagedResultDto<OrderSelectItemDto>>>> ListForDeliverySelect(
        [FromQuery] string? q, [FromQuery] int skip = 0, [FromQuery] int take = 25, CancellationToken ct = default)
        => Ok(await mediator.Send(new ListOrdersForDeliverySelectQuery(q, skip, take), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<OrderResponseDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id), ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<OrderResponseDto>>> Create(
        [FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var address = new DeliveryAddressDto(
            request.DeliveryAddress.ZipCode, request.DeliveryAddress.Street,
            request.DeliveryAddress.Number, request.DeliveryAddress.Neighborhood,
            request.DeliveryAddress.City, request.DeliveryAddress.State);
        var items = request.Items.Select(i => new OrderItemCommand(i.ProductId, i.Quantity)).ToList();
        var result = await mediator.Send(
            new CreateOrderCommand(
                request.CustomerName,
                request.WhatsAppPhone,
                request.Description,
                address,
                items,
                User.GetUserId()),
            ct);
        if (!result.Success || result.Data is null) return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<OrderResponseDto>>> Update(
        Guid id, [FromBody] UpdateOrderRequest request, CancellationToken ct)
    {
        var address = new DeliveryAddressDto(
            request.DeliveryAddress.ZipCode, request.DeliveryAddress.Street,
            request.DeliveryAddress.Number, request.DeliveryAddress.Neighborhood,
            request.DeliveryAddress.City, request.DeliveryAddress.State);
        var items = request.Items.Select(i => new OrderItemCommand(i.ProductId, i.Quantity)).ToList();
        var result = await mediator.Send(
            new UpdateOrderCommand(
                id,
                request.CustomerName,
                request.WhatsAppPhone,
                request.Description,
                address,
                items),
            ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/start-attendance")]
    public async Task<ActionResult<Result<OrderResponseDto>>> StartAttendance(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new StartAttendanceCommand(id), ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<Result<OrderResponseDto>>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new RejectOrderCommand(id), ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("deliveries")]
    public async Task<ActionResult<Result<OrderResponseDto>>> RegisterDelivery(
        [FromBody] RegisterDeliveryRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RegisterDeliveryCommand(request.OrderNumber, request.DeliveredAtUtc), ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
