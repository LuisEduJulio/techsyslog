using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Repositories;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Application.Orders.CreateOrder;
public sealed class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    INotificationRepository notificationRepository,
    IRealTimeNotifier realTimeNotifier,
    ICacheService cache) : IRequestHandler<CreateOrderCommand, Result<OrderResponseDto>>
{
    private static readonly char[] Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
    public async Task<Result<OrderResponseDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        string orderNumber;

        do
        {
            orderNumber = GenerateOrderNumber();
        }

        while (await orderRepository.ExistsByOrderNumberAsync(orderNumber, cancellationToken));

        var orderItems = new List<OrderItem>();
        var productsToUpdate = new List<Product>();

        foreach (var itemCmd in request.Items)
        {
            var product = await productRepository.GetByIdAsync(itemCmd.ProductId, cancellationToken);

            if (product is null)
                return Result<OrderResponseDto>.Fail($"Product '{itemCmd.ProductId}' not found.");

            if (product.Status != ProductStatus.Active)
                return Result<OrderResponseDto>.Fail($"Product '{product.Name}' is not active.");

            if (product.Stock < itemCmd.Quantity)
                return Result<OrderResponseDto>.Fail(
                    $"Insufficient stock for '{product.Name}'. Available: {product.Stock}, requested: {itemCmd.Quantity}.");

            product.DecrementStock(itemCmd.Quantity);
            productsToUpdate.Add(product);
            orderItems.Add(OrderItem.Create(product.Id, product.Name, product.Ean, itemCmd.Quantity, product.Value));
        }

        var address = DeliveryAddress.Create(
            request.DeliveryAddress.ZipCode,
            request.DeliveryAddress.Street,
            request.DeliveryAddress.Number,
            request.DeliveryAddress.Neighborhood,
            request.DeliveryAddress.City,
            request.DeliveryAddress.State);

        var whatsAppPhone = WhatsAppPhone.Create(request.WhatsAppPhone);

        var order = Order.Create(
            Guid.NewGuid(),
            orderNumber,
            request.CustomerName,
            whatsAppPhone,
            request.Description,
            address,
            orderItems,
            request.CreatedByUserId);

        await orderRepository.AddAsync(order, cancellationToken);

        foreach (var product in productsToUpdate)
            await productRepository.UpdateAsync(product, cancellationToken);

        var notification = Notification.Create(
            Guid.NewGuid(),
            NotificationType.OrderCreated,
            "Novo pedido cadastrado",
            $"Pedido {order.OrderNumber} foi cadastrado.",
            order.Id,
            order.OrderNumber);

        await notificationRepository.AddAsync(notification, cancellationToken);

        var orderDto = EntityMapper.ToDto(order);
        var notificationDto = EntityMapper.ToDto(notification, isRead: false);

        await realTimeNotifier.NotifyOrderCreatedAsync(orderDto, notificationDto, cancellationToken);
        await CacheInvalidation.InvalidateProductsAndOrdersAsync(cache, cancellationToken);

        return Result<OrderResponseDto>.Ok(orderDto, "Order created successfully.");
    }
    private static string GenerateOrderNumber()
    {
        Span<char> buffer = stackalloc char[7];
        for (var i = 0; i < 3; i++)
            buffer[i] = Letters[Random.Shared.Next(Letters.Length)];
        for (var i = 3; i < 7; i++)
            buffer[i] = (char)('0' + Random.Shared.Next(10));
        return new string(buffer);
    }
}