using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.CreateOrder;
public sealed record CreateOrderCommand(
    string CustomerName,
    string WhatsAppPhone,
    string Description,
    DeliveryAddressDto DeliveryAddress,
    IReadOnlyList<OrderItemCommand> Items,
    Guid CreatedByUserId) : IRequest<Result<OrderResponseDto>>;