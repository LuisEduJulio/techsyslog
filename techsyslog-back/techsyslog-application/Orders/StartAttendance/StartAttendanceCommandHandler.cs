using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.StartAttendance;
public sealed class StartAttendanceCommandHandler(IOrderRepository orderRepository, ICacheService cache)
    : IRequestHandler<StartAttendanceCommand, Result<OrderResponseDto>>
{
    public async Task<Result<OrderResponseDto>> Handle(
        StartAttendanceCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
            return Result<OrderResponseDto>.Fail("Order not found.");

        try
        {
            order.StartAttendance();
        }
        catch (DomainException ex)
        {
            return Result<OrderResponseDto>.Fail(ex.Message);
        }

        await orderRepository.UpdateAsync(order, cancellationToken);
        await CacheInvalidation.InvalidateOrdersAsync(cache, cancellationToken);
        return Result<OrderResponseDto>.Ok(EntityMapper.ToDto(order), "Order is now in attendance.");
    }
}