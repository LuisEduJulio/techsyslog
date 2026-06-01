using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.RegisterDelivery;
public sealed record RegisterDeliveryCommand(string OrderNumber, DateTime DeliveredAtUtc)
    : IRequest<Result<OrderResponseDto>>;