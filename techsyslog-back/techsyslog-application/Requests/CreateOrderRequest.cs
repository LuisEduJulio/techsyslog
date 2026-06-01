namespace Techsyslog.Application.Requests;
public sealed record CreateOrderRequest(
    string CustomerName,
    string WhatsAppPhone,
    string Description,
    DeliveryAddressRequest DeliveryAddress,
    IReadOnlyList<OrderItemRequest> Items);