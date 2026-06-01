using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.ListOrdersForDeliverySelect;
public sealed record ListOrdersForDeliverySelectQuery(string? Search, int Skip, int Take)
    : IRequest<Result<PagedResultDto<OrderSelectItemDto>>>;