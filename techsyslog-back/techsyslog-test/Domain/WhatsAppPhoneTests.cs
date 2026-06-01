using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.ValueObjects;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class WhatsAppPhoneTests
{
    [Fact(DisplayName = "Telefone com 11 dígitos deve ser normalizado com código do país")]
    public void Create_WithElevenDigits_ShouldAddCountryCode()
    {
        var digits = BogusFakers.WhatsAppPhoneDigits()[2..];

        var phone = WhatsAppPhone.Create(digits);

        phone.Value.Should().StartWith("55");
        phone.Value.Should().HaveLength(13);
    }

    [Fact(DisplayName = "Telefone formatado deve ser aceito e armazenado em formato canônico")]
    public void Create_WithFormattedInput_ShouldStoreCanonical()
    {
        var phone = WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneFormatted());

        phone.Value.Should().HaveLength(13);
        phone.Formatted.Should().MatchRegex(@"^\(\d{2}\) 9\d{4}-\d{4}$");
    }

    [Theory(DisplayName = "Telefones inválidos devem ser rejeitados")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("1187654321")]
    [InlineData("551187654321")]
    public void Create_WithInvalidInput_ShouldThrow(string input)
    {
        var act = () => WhatsAppPhone.Create(input);

        act.Should().Throw<DomainException>().WithMessage("Invalid WhatsApp phone number.");
    }

    [Fact(DisplayName = "TryCreate com telefone válido deve retornar true")]
    public void TryCreate_WithValidPhone_ShouldReturnTrue()
    {
        var valid = BogusFakers.WhatsAppPhoneDigits();

        var ok = WhatsAppPhone.TryCreate(valid, out var phone);

        ok.Should().BeTrue();
        phone.Should().NotBeNull();
    }
}
