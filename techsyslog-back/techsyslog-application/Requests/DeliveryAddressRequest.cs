namespace Techsyslog.Application.Requests;
public sealed record DeliveryAddressRequest(
    string ZipCode,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string State);