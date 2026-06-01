using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.ValueObjects;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class DeliveryAddressTests
{
    [Fact(DisplayName = "Criar endereço com CEP formatado deve normalizar apenas os dígitos")]
    public void Create_WithFormattedZip_ShouldNormalizeDigits()
    {
        // Arrange
        var digits = BogusFakers.ZipCodeDigits();
        var zip = $"{digits[..5]}-{digits[5..]}";

        // Act
        var address = DeliveryAddress.Create(
            zip,
            BogusFakers.StreetName(),
            BogusFakers.StreetNumber(),
            BogusFakers.Neighborhood(),
            BogusFakers.City(),
            BogusFakers.StateAbbr());

        // Assert
        address.ZipCode.Should().Be(digits);
        address.FormattedZipCode.Should().Be(zip);
    }
    [Fact(DisplayName = "Criar endereço sem rua deve lançar exceção")]
    public void Create_WithMissingStreet_ShouldThrow()
    {
        // Act
        var act = () => DeliveryAddress.Create(
            BogusFakers.ZipCodeDigits(),
            BogusFakers.EmptyStreet(),
            BogusFakers.StreetNumber(),
            BogusFakers.Neighborhood(),
            BogusFakers.City(),
            BogusFakers.StateAbbr());

        // Assert
        act.Should().Throw<DomainException>().WithMessage("Street is required.");
    }
    [Fact(DisplayName = "Normalizar CEP deve manter somente dígitos")]
    public void NormalizeZipCode_ShouldKeepOnlyDigits()
    {
        // Arrange
        var digits = BogusFakers.ZipCodeDigits();
        var formatted = $"{digits[..5]}-{digits[5..]}";

        // Act
        var result = DeliveryAddress.NormalizeZipCode(formatted);

        // Assert
        result.Should().Be(digits);
    }
}
