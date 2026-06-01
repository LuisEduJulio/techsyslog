namespace Techsyslog.Application.Requests;
public sealed record UpdateOrderRequest(
    string CustomerName,
    string WhatsAppPhone,
    string Description,
    DeliveryAddressRequest DeliveryAddress,
    IReadOnlyList<OrderItemRequest> Items);