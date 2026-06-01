namespace Techsyslog.Application.Requests;
public sealed record OrderItemRequest(Guid ProductId, int Quantity);