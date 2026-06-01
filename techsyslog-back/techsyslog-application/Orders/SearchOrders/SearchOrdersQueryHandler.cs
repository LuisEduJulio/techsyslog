using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.SearchOrders;
public sealed class SearchOrdersQueryHandler(IOrderRepository orderRepository, ICacheService cache)
    : IRequestHandler<SearchOrdersQuery, Result<PagedResultDto<OrderResponseDto>>>
{
    public async Task<Result<PagedResultDto<OrderResponseDto>>> Handle(
        SearchOrdersQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 100);
        var skip = Math.Max(0, request.Skip);
        var cacheKey = CacheKeys.OrdersSearch(request.Search, skip, take);

        var cached = await cache.GetAsync<Result<PagedResultDto<OrderResponseDto>>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var (items, total) = await orderRepository.SearchAsync(request.Search, skip, take, cancellationToken);
        var dtos = items.Select(EntityMapper.ToDto).ToList();
        var result = Result<PagedResultDto<OrderResponseDto>>.Ok(new PagedResultDto<OrderResponseDto>(dtos, total));
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
