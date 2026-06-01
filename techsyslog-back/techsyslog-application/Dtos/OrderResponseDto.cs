namespace Techsyslog.Application.Dtos;
public sealed record OrderResponseDto(
    Guid Id,
    string OrderNumber,
    string CustomerName,
    string WhatsAppPhone,
    string WhatsAppPhoneFormatted,
    string Description,
    decimal Value,
    DeliveryAddressDto DeliveryAddress,
    IReadOnlyList<OrderItemDto> Items,
    string Status,
    DateTime? FinishedAtUtc,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);