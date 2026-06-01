using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.ListOrdersForDeliverySelect;
public sealed class ListOrdersForDeliverySelectQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<ListOrdersForDeliverySelectQuery, Result<PagedResultDto<OrderSelectItemDto>>>
{
    public async Task<Result<PagedResultDto<OrderSelectItemDto>>> Handle(
        ListOrdersForDeliverySelectQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 100);
        var skip = Math.Max(0, request.Skip);

        var (items, total) = await orderRepository.ListForDeliverySelectAsync(
            request.Search, skip, take, cancellationToken);

        var dtos = items
            .Select(o => new OrderSelectItemDto(o.Id, o.OrderNumber, o.CreatedAtUtc))
            .ToList();

        return Result<PagedResultDto<OrderSelectItemDto>>.Ok(new PagedResultDto<OrderSelectItemDto>(dtos, total));
    }
}