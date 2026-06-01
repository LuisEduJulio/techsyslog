namespace Techsyslog.Application.Dtos;
public sealed record DeliveryAddressDto(
    string ZipCode,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string State);