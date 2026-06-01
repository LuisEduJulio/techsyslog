namespace Techsyslog.Application.Orders.CreateOrder;
public sealed record OrderItemCommand(Guid ProductId, int Quantity);