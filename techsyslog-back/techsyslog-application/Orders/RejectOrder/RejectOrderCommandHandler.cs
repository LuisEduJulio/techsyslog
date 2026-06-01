using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.RejectOrder;
public sealed class RejectOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    INotificationRepository notificationRepository,
    IRealTimeNotifier realTimeNotifier,
    ICacheService cache) : IRequestHandler<RejectOrderCommand, Result<OrderResponseDto>>
{
    public async Task<Result<OrderResponseDto>> Handle(
        RejectOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
            return Result<OrderResponseDto>.Fail("Order not found.");

        try
        {
            order.Cancel();
        }
        catch (DomainException ex)
        {
            return Result<OrderResponseDto>.Fail(ex.Message);
        }

        foreach (var item in order.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is not null)
            {
                product.Update(product.Ean, product.Name, product.Value,
                    product.Stock + item.Quantity, product.Status);
                await productRepository.UpdateAsync(product, cancellationToken);
            }
        }

        await orderRepository.UpdateAsync(order, cancellationToken);

        var notification = Notification.Create(
            Guid.NewGuid(),
            NotificationType.OrderCancelled,
            "Pedido cancelado",
            $"Pedido {order.OrderNumber} foi recusado.",
            order.Id,
            order.OrderNumber);

        await notificationRepository.AddAsync(notification, cancellationToken);

        var orderDto = EntityMapper.ToDto(order);
        var notificationDto = EntityMapper.ToDto(notification, isRead: false);

        await realTimeNotifier.NotifyOrderCreatedAsync(orderDto, notificationDto, cancellationToken);
        await CacheInvalidation.InvalidateProductsAndOrdersAsync(cache, cancellationToken);

        return Result<OrderResponseDto>.Ok(orderDto, "Order cancelled successfully.");
    }
}