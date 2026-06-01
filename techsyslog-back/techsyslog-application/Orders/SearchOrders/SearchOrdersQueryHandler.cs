using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.SearchOrders;
public sealed class SearchOrdersQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<SearchOrdersQuery, Result<PagedResultDto<OrderResponseDto>>>
{
    public async Task<Result<PagedResultDto<OrderResponseDto>>> Handle(
        SearchOrdersQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 100);
        var skip = Math.Max(0, request.Skip);

        var (items, total) = await orderRepository.SearchAsync(request.Search, skip, take, cancellationToken);
        var dtos = items.Select(EntityMapper.ToDto).ToList();

        return Result<PagedResultDto<OrderResponseDto>>.Ok(new PagedResultDto<OrderResponseDto>(dtos, total));
    }
}