using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.Repositories;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Application.Orders.UpdateOrder;
public sealed class UpdateOrderCommandHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    ICacheService cache) : IRequestHandler<UpdateOrderCommand, Result<OrderResponseDto>>
{
    public async Task<Result<OrderResponseDto>> Handle(
        UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
            return Result<OrderResponseDto>.Fail("Order not found.");

        if (order.Status != OrderStatus.Pending)
            return Result<OrderResponseDto>.Fail("Only pending orders can be edited.");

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

        var newOrderItems = new List<OrderItem>();
        var productsToUpdate = new List<(Domain.Entities.Product product, int quantity)>();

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

            newOrderItems.Add(OrderItem.Create(product.Id, product.Name, product.Ean, itemCmd.Quantity, product.Value));
            productsToUpdate.Add((product, itemCmd.Quantity));
        }

        var address = DeliveryAddress.Create(
            request.DeliveryAddress.ZipCode,
            request.DeliveryAddress.Street,
            request.DeliveryAddress.Number,
            request.DeliveryAddress.Neighborhood,
            request.DeliveryAddress.City,
            request.DeliveryAddress.State);

        var whatsAppPhone = WhatsAppPhone.Create(request.WhatsAppPhone);

        try
        {
            order.Update(request.CustomerName, whatsAppPhone, request.Description, address, newOrderItems);
        }
        catch (DomainException ex)
        {
            return Result<OrderResponseDto>.Fail(ex.Message);
        }

        foreach (var (product, quantity) in productsToUpdate)
        {
            product.DecrementStock(quantity);
            await productRepository.UpdateAsync(product, cancellationToken);
        }

        await orderRepository.UpdateAsync(order, cancellationToken);
        await CacheInvalidation.InvalidateProductsAndOrdersAsync(cache, cancellationToken);

        return Result<OrderResponseDto>.Ok(EntityMapper.ToDto(order), "Order updated successfully.");
    }
}