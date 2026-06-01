using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;

namespace Techsyslog.Domain.Entities;
public sealed class Product
{
    public Guid Id { get; private set; }
    public string Ean { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal Value { get; private set; }
    public int Stock { get; private set; }
    public ProductStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    private Product() { }
    public static Product Create(Guid id, string ean, string name, decimal value, int stock)
    {
        if (string.IsNullOrWhiteSpace(ean))
            throw new DomainException("EAN is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if (value <= 0)
            throw new DomainException("Product value must be greater than zero.");

        if (stock < 0)
            throw new DomainException("Stock cannot be negative.");

        return new Product
        {
            Id = id,
            Ean = ean.Trim(),
            Name = name.Trim(),
            Value = decimal.Round(value, 2, MidpointRounding.AwayFromZero),
            Stock = stock,
            Status = ProductStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
    public void Update(string ean, string name, decimal value, int stock, ProductStatus status)
    {
        if (string.IsNullOrWhiteSpace(ean))
            throw new DomainException("EAN is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if (value <= 0)
            throw new DomainException("Product value must be greater than zero.");

        if (stock < 0)
            throw new DomainException("Stock cannot be negative.");

        Ean = ean.Trim();
        Name = name.Trim();
        Value = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        Stock = stock;
        Status = status;
    }
    public void DecrementStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (Stock < quantity)
            throw new DomainException($"Insufficient stock for product '{Name}'. Available: {Stock}, requested: {quantity}.");

        Stock -= quantity;
    }
    public static Product FromPersistence(
        Guid id, string ean, string name, decimal value,
        int stock, ProductStatus status, DateTime createdAtUtc) =>
        new()
        {
            Id = id,
            Ean = ean,
            Name = name,
            Value = value,
            Stock = stock,
            Status = status,
            CreatedAtUtc = createdAtUtc
        };
}