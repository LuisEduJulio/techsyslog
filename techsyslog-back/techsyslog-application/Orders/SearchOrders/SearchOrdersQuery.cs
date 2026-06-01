using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.SearchOrders;
public sealed record SearchOrdersQuery(string? Search, int Skip, int Take) : IRequest<Result<PagedResultDto<OrderResponseDto>>>;