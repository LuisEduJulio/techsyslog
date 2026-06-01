using Techsyslog.Domain.Exceptions;

namespace Techsyslog.Domain.ValueObjects;

public sealed class OrderItem
{
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string Ean { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => Quantity * UnitPrice;
    private OrderItem() { }
    public static OrderItem Create(Guid productId, string productName, string ean, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero.");

        return new OrderItem
        {
            ProductId = productId,
            ProductName = productName,
            Ean = ean,
            Quantity = quantity,
            UnitPrice = decimal.Round(unitPrice, 2, MidpointRounding.AwayFromZero)
        };
    }
    public static OrderItem FromPersistence(
        Guid productId, string productName, string ean, int quantity, decimal unitPrice) =>
        new()
        {
            ProductId = productId,
            ProductName = productName,
            Ean = ean,
            Quantity = quantity,
            UnitPrice = unitPrice
        };
}