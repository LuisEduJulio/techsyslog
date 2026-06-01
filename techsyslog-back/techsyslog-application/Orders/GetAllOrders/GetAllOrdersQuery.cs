using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.GetAllOrders;
public sealed record GetAllOrdersQuery : IRequest<Result<IReadOnlyList<OrderResponseDto>>>;