namespace Techsyslog.Application.Requests;
public sealed record CreateProductRequest(string Ean, string Name, decimal Value, int Stock);