using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.GetOrderById;
public sealed record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderResponseDto>>;