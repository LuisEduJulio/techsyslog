namespace Techsyslog.Application.Requests;
public sealed record RegisterDeliveryRequest(string OrderNumber, DateTime DeliveredAtUtc);