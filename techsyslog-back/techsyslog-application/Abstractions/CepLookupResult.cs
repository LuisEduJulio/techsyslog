namespace Techsyslog.Application.Abstractions;
public sealed record CepLookupResult(
    string ZipCode,
    string Street,
    string Neighborhood,
    string City,
    string State);