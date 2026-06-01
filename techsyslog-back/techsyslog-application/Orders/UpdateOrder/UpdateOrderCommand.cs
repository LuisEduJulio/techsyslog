using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.UpdateOrder;
public sealed record UpdateOrderCommand(
    Guid OrderId,
    string CustomerName,
    string WhatsAppPhone,
    string Description,
    DeliveryAddressDto DeliveryAddress,
    IReadOnlyList<OrderItemCommand> Items) : IRequest<Result<OrderResponseDto>>;