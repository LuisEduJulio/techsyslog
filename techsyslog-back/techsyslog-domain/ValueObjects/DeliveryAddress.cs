using Techsyslog.Domain.Exceptions;

namespace Techsyslog.Domain.ValueObjects;
public sealed class DeliveryAddress
{
    public string ZipCode { get; }
    public string Street { get; }
    public string Number { get; }
    public string Neighborhood { get; }
    public string City { get; }
    public string State { get; }
    private DeliveryAddress(
        string zipCode,
        string street,
        string number,
        string neighborhood,
        string city,
        string state)
    {
        ZipCode = zipCode;
        Street = street;
        Number = number;
        Neighborhood = neighborhood;
        City = city;
        State = state;
    }
    public static DeliveryAddress Create(
        string zipCode,
        string street,
        string number,
        string neighborhood,
        string city,
        string state)
    {
        if (string.IsNullOrWhiteSpace(zipCode))
            throw new DomainException("CEP is required.");

        if (string.IsNullOrWhiteSpace(street))
            throw new DomainException("Street is required.");

        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("Address number is required.");

        if (string.IsNullOrWhiteSpace(neighborhood))
            throw new DomainException("Neighborhood is required.");

        if (string.IsNullOrWhiteSpace(city))
            throw new DomainException("City is required.");

        if (string.IsNullOrWhiteSpace(state))
            throw new DomainException("State is required.");

        return new DeliveryAddress(
            NormalizeZipCode(zipCode),
            street.Trim(),
            number.Trim(),
            neighborhood.Trim(),
            city.Trim(),
            state.Trim().ToUpperInvariant());
    }
    public static string NormalizeZipCode(string zipCode) =>
        new([.. zipCode.Where(char.IsDigit)]);
    public string FormattedZipCode =>
        ZipCode.Length == 8
            ? $"{ZipCode[..5]}-{ZipCode[5..]}"
            : ZipCode;
}