namespace Techsyslog.Domain.Orders;
public sealed record OrderDeliverySelectItem(Guid Id, string OrderNumber, DateTime CreatedAtUtc);