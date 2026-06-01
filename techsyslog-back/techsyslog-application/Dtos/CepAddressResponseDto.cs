namespace Techsyslog.Application.Dtos;
public sealed record CepAddressResponseDto(
    string ZipCode,
    string Street,
    string Neighborhood,
    string City,
    string State);