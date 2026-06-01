using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.RejectOrder;
public sealed record RejectOrderCommand(Guid OrderId) : IRequest<Result<OrderResponseDto>>;