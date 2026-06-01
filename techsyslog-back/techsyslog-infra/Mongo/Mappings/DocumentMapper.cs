using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.ValueObjects;
using Techsyslog.Infra.Mongo.Documents;

namespace Techsyslog.Infra.Mongo.Mappings;
public static class DocumentMapper
{
    public static User ToDomain(UserDocument doc) =>
        User.FromPersistence(doc.Id,
            doc.Name,
            doc.Email,
            doc.PasswordHash,
            doc.CreatedAtUtc);
    public static UserDocument ToDocument(User user) =>
        new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            CreatedAtUtc = user.CreatedAtUtc
        };
    public static Order ToDomain(OrderDocument doc)
    {
        var address = DeliveryAddress.Create(
            doc.ZipCode, doc.Street, doc.Number,
            doc.Neighborhood, doc.City, doc.State);

        var items = (doc.Items ?? []).Select(ToDomain).ToList();

        return Order.FromPersistence(
            doc.Id, doc.OrderNumber, doc.CustomerName, doc.WhatsAppPhone, doc.Description,
            doc.Value, address, items, (OrderStatus)doc.Status,
            doc.FinishedAtUtc ?? doc.DeliveredAtUtc, doc.CreatedByUserId,
            doc.CreatedAtUtc, doc.UpdatedAtUtc);
    }
    public static OrderDocument ToDocument(Order order) =>
        new()
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerName = order.CustomerName,
            WhatsAppPhone = order.WhatsAppPhone,
            Description = order.Description,
            Value = order.Value,
            ZipCode = order.DeliveryAddress.ZipCode,
            Street = order.DeliveryAddress.Street,
            Number = order.DeliveryAddress.Number,
            Neighborhood = order.DeliveryAddress.Neighborhood,
            City = order.DeliveryAddress.City,
            State = order.DeliveryAddress.State,
            Items = order.Items.Select(ToDocument).ToList(),
            Status = (int)order.Status,
            FinishedAtUtc = order.FinishedAtUtc,
            CreatedByUserId = order.CreatedByUserId,
            CreatedAtUtc = order.CreatedAtUtc,
            UpdatedAtUtc = order.UpdatedAtUtc
        };
    public static OrderItem ToDomain(OrderItemDocument doc) =>
        OrderItem.FromPersistence(doc.ProductId,
            doc.ProductName,
            doc.Ean,
            doc.Quantity,
            doc.UnitPrice);
    public static OrderItemDocument ToDocument(OrderItem item) =>
        new()
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Ean = item.Ean,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        };
    public static Product ToDomain(ProductDocument doc) =>
        Product.FromPersistence(doc.Id,
            doc.Ean,
            doc.Name,
            doc.Value,
            doc.Stock,
            (ProductStatus)doc.Status,
            doc.CreatedAtUtc);
    public static ProductDocument ToDocument(Product product) =>
        new()
        {
            Id = product.Id,
            Ean = product.Ean,
            Name = product.Name,
            Value = product.Value,
            Stock = product.Stock,
            Status = (int)product.Status,
            CreatedAtUtc = product.CreatedAtUtc
        };
    public static Notification ToDomain(NotificationDocument doc) =>
        Notification.FromPersistence(
            doc.Id,
            (NotificationType)doc.Type,
            doc.Title,
            doc.Message,
            doc.OrderId,
            doc.OrderNumber,
            doc.CreatedAtUtc);
    public static NotificationDocument ToDocument(Notification notification) =>
        new()
        {
            Id = notification.Id,
            Type = (int)notification.Type,
            Title = notification.Title,
            Message = notification.Message,
            OrderId = notification.OrderId,
            OrderNumber = notification.OrderNumber,
            CreatedAtUtc = notification.CreatedAtUtc
        };

    public static NotificationReadLog ToDomain(NotificationReadLogDocument doc) =>
        NotificationReadLog.FromPersistence(doc.Id, doc.UserId, doc.NotificationId, doc.ReadAtUtc);
    public static NotificationReadLogDocument ToDocument(NotificationReadLog log) =>
        new()
        {
            Id = log.Id,
            UserId = log.UserId,
            NotificationId = log.NotificationId,
            ReadAtUtc = log.ReadAtUtc
        };
}