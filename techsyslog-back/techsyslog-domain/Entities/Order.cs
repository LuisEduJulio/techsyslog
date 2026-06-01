using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Domain.Entities;
public sealed class Order
{
    public Guid Id { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string WhatsAppPhone { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Value { get; private set; }
    public DeliveryAddress DeliveryAddress { get; private set; } = null!;
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public OrderStatus Status { get; private set; }
    public DateTime? FinishedAtUtc { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private readonly List<OrderItem> _items = [];
    private Order() { }
    public static Order Create(
        Guid id, string orderNumber, string customerName, WhatsAppPhone whatsAppPhone,
        string description, DeliveryAddress deliveryAddress, IReadOnlyList<OrderItem> items,
        Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
            throw new DomainException("Order number is required.");
        if (string.IsNullOrWhiteSpace(customerName))
            throw new DomainException("Customer name is required.");
        if (whatsAppPhone is null)
            throw new DomainException("WhatsApp phone is required.");
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Description is required.");
        if (items is null || items.Count == 0)
            throw new DomainException("Order must have at least one item.");

        var now = DateTime.UtcNow;
        var order = new Order
        {
            Id = id,
            OrderNumber = orderNumber.Trim().ToUpperInvariant(),
            CustomerName = customerName.Trim(),
            WhatsAppPhone = whatsAppPhone.Value,
            Description = description.Trim(),
            DeliveryAddress = deliveryAddress,
            Status = OrderStatus.Pending,
            CreatedByUserId = createdByUserId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        order._items.AddRange(items);
        order.Value = decimal.Round(items.Sum(i => i.TotalPrice), 2, MidpointRounding.AwayFromZero);
        return order;
    }
    public void StartAttendance()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only pending orders can be put in attendance.");
        Status = OrderStatus.InAttendance;
        UpdatedAtUtc = DateTime.UtcNow;
    }
    public void Finish(DateTime finishedAtUtc)
    {
        if (Status == OrderStatus.Finished)
            throw new DomainException("Order has already been finished.");
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Cancelled orders cannot be finished.");
        if (finishedAtUtc > DateTime.UtcNow.AddMinutes(5))
            throw new DomainException("Finish date cannot be in the future.");
        Status = OrderStatus.Finished;
        FinishedAtUtc = finishedAtUtc;
        UpdatedAtUtc = DateTime.UtcNow;
    }
    public void Cancel()
    {
        if (Status == OrderStatus.Finished)
            throw new DomainException("Finished orders cannot be cancelled.");
        if (Status == OrderStatus.Cancelled)
            throw new DomainException("Order has already been cancelled.");
        Status = OrderStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }
    public void Update(
        string customerName, WhatsAppPhone whatsAppPhone, string description,
        DeliveryAddress deliveryAddress, IReadOnlyList<OrderItem> newItems)
    {
        if (Status != OrderStatus.Pending && Status != OrderStatus.InAttendance)
            throw new DomainException("Only pending or in-attendance orders can be edited.");
        if (string.IsNullOrWhiteSpace(customerName))
            throw new DomainException("Customer name is required.");
        if (whatsAppPhone is null)
            throw new DomainException("WhatsApp phone is required.");
        if (newItems is null || newItems.Count == 0)
            throw new DomainException("Order must have at least one item.");
        CustomerName = customerName.Trim();
        WhatsAppPhone = whatsAppPhone.Value;
        Description = description.Trim();
        DeliveryAddress = deliveryAddress;
        _items.Clear();
        _items.AddRange(newItems);
        Value = decimal.Round(newItems.Sum(i => i.TotalPrice), 2, MidpointRounding.AwayFromZero);
        UpdatedAtUtc = DateTime.UtcNow;
    }
    public static Order FromPersistence(
        Guid id, string orderNumber, string customerName, string whatsAppPhone, string description,
        decimal value, DeliveryAddress deliveryAddress, IReadOnlyList<OrderItem> items,
        OrderStatus status, DateTime? finishedAtUtc, Guid createdByUserId, DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        var order = new Order
        {
            Id = id,
            OrderNumber = orderNumber,
            CustomerName = customerName ?? string.Empty,
            WhatsAppPhone = whatsAppPhone ?? string.Empty,
            Description = description,
            Value = value,
            DeliveryAddress = deliveryAddress,
            Status = status,
            FinishedAtUtc = finishedAtUtc,
            CreatedByUserId = createdByUserId,
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = updatedAtUtc
        };
        order._items.AddRange(items);
        return order;
    }
}