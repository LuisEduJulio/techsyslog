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

namespace Techsyslog.Application.Orders.RegisterDelivery;
public sealed class RegisterDeliveryCommandHandler(
    IOrderRepository orderRepository,
    INotificationRepository notificationRepository,
    IRealTimeNotifier realTimeNotifier,
    ICacheService cache) : IRequestHandler<RegisterDeliveryCommand, Result<OrderResponseDto>>
{
    public async Task<Result<OrderResponseDto>> Handle(RegisterDeliveryCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByOrderNumberAsync(
            request.OrderNumber.Trim().ToUpperInvariant(),
            cancellationToken);

        if (order is null)
            return Result<OrderResponseDto>.Fail("Order not found.");

        try
        {
            order.Finish(request.DeliveredAtUtc);
        }
        catch (DomainException ex)
        {
            return Result<OrderResponseDto>.Fail(ex.Message);
        }

        await orderRepository.UpdateAsync(order, cancellationToken);

        var notification = Notification.Create(
            Guid.NewGuid(),
            NotificationType.DeliveryRegistered,
            "Entrega registrada",
            $"Pedido {order.OrderNumber} foi entregue em {order.FinishedAtUtc:dd/MM/yyyy HH:mm}.",
            order.Id,
            order.OrderNumber);

        await notificationRepository.AddAsync(notification, cancellationToken);

        var orderDto = EntityMapper.ToDto(order);
        var notificationDto = EntityMapper.ToDto(notification, isRead: false);

        await realTimeNotifier.NotifyDeliveryRegisteredAsync(orderDto, notificationDto, cancellationToken);
        await CacheInvalidation.InvalidateOrdersAsync(cache, cancellationToken);

        return Result<OrderResponseDto>.Ok(orderDto, "Delivery registered successfully.");
    }
}