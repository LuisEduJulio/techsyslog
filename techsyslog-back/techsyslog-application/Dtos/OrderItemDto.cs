namespace Techsyslog.Application.Dtos;
public sealed record OrderItemDto(
    Guid ProductId,
    string ProductName,
    string Ean,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);