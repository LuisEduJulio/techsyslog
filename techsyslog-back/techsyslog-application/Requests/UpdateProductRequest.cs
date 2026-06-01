namespace Techsyslog.Application.Requests;
public sealed record UpdateProductRequest(string Ean, string Name, decimal Value, int Stock, string Status);