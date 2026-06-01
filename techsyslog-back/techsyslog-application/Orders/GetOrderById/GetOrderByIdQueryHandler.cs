using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.GetOrderById;
public sealed class GetOrderByIdQueryHandler(IOrderRepository orderRepository, ICacheService cache)
    : IRequestHandler<GetOrderByIdQuery, Result<OrderResponseDto>>
{
    public async Task<Result<OrderResponseDto>> Handle(
        GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.OrderById(request.Id);
        var cached = await cache.GetAsync<Result<OrderResponseDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var order = await orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null)
            return Result<OrderResponseDto>.Fail("Order not found.");

        var result = Result<OrderResponseDto>.Ok(EntityMapper.ToDto(order));
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
