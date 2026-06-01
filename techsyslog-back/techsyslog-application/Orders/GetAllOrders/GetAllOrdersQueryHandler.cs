using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.GetAllOrders;
public sealed class GetAllOrdersQueryHandler(IOrderRepository orderRepository, ICacheService cache)
    : IRequestHandler<GetAllOrdersQuery, Result<IReadOnlyList<OrderResponseDto>>>
{
    public async Task<Result<IReadOnlyList<OrderResponseDto>>> Handle(
        GetAllOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.OrdersAll();
        var cached = await cache.GetAsync<Result<IReadOnlyList<OrderResponseDto>>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var orders = await orderRepository.GetAllAsync(cancellationToken);
        var result = Result<IReadOnlyList<OrderResponseDto>>.Ok(orders.Select(EntityMapper.ToDto).ToList());
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
