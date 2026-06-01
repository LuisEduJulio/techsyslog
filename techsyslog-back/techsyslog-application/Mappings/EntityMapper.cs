using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Application.Mappings;
public static class EntityMapper
{
    public static UserResponseDto ToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.CreatedAtUtc);
    public static OrderResponseDto ToDto(Order order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.CustomerName,
            order.WhatsAppPhone,
            WhatsAppPhone.FormatStored(order.WhatsAppPhone),
            order.Description,
            order.Value,
            ToDto(order.DeliveryAddress),
            order.Items.Select(ToDto).ToList(),
            order.Status.ToString(),
            order.FinishedAtUtc,
            order.CreatedByUserId,
            order.CreatedAtUtc,
            order.UpdatedAtUtc);
    public static DeliveryAddressDto ToDto(DeliveryAddress address) =>
        new(address.FormattedZipCode,
            address.Street,
            address.Number,
            address.Neighborhood,
            address.City,
            address.State);
    public static OrderItemDto ToDto(OrderItem item) =>
        new(item.ProductId,
            item.ProductName,
            item.Ean,
            item.Quantity,
            item.UnitPrice,
            item.TotalPrice);
    public static ProductResponseDto ToDto(Product product) =>
        new(product.Id,
            product.Ean,
            product.Name,
            product.Value,
            product.Stock,
            product.Status.ToString(),
            product.CreatedAtUtc);
    public static NotificationResponseDto ToDto(Notification notification, bool isRead) =>
        new(notification.Id,
            notification.Type.ToString(),
            notification.Title,
            notification.Message,
            notification.OrderId,
            notification.OrderNumber,
            notification.CreatedAtUtc,
            isRead);
}