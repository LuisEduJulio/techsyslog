using Techsyslog.Domain.Exceptions;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class UserAndOrderItemTests
{
    [Fact(DisplayName = "Criação de usuário deve normalizar o e-mail para minúsculas")]
    public void User_Create_ShouldNormalizeEmail()
    {
        // Arrange
        var email = BogusFakers.Email();
        var paddedEmail = $"  {email.ToUpperInvariant()}  ";

        // Act
        var user = Techsyslog.Domain.Entities.User.Create(
            BogusFakers.NewGuid(),
            BogusFakers.PersonName(),
            paddedEmail,
            BogusFakers.PasswordHashPlaceholder());

        // Assert
        user.Email.Should().Be(email.ToLowerInvariant());
    }
    [Fact(DisplayName = "Criação de usuário sem nome deve lançar exceção")]
    public void User_Create_WithEmptyName_ShouldThrow()
    {
        // Act
        var act = () => Techsyslog.Domain.Entities.User.Create(
            BogusFakers.NewGuid(),
            BogusFakers.EmptyPersonName(),
            BogusFakers.Email(),
            BogusFakers.PasswordHashPlaceholder());

        // Assert
        act.Should().Throw<DomainException>();
    }
    [Fact(DisplayName = "Preço total do item deve ser quantidade multiplicada pelo preço unitário")]
    public void OrderItem_TotalPrice_ShouldMultiplyQuantityAndUnitPrice()
    {
        // Arrange
        var quantity = BogusFakers.Quantity(2, 10);
        var unitPrice = BogusFakers.UnitPrice();
        var item = BogusFakers.CreateOrderItem(quantity: quantity, unitPrice: unitPrice);

        // Assert
        item.TotalPrice.Should().Be(decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero));
    }
    [Fact(DisplayName = "Criação de item de pedido com quantidade zero deve lançar exceção")]
    public void OrderItem_Create_WithZeroQuantity_ShouldThrow()
    {
        // Act
        var act = () => Techsyslog.Domain.ValueObjects.OrderItem.Create(
            BogusFakers.NewGuid(),
            BogusFakers.ProductName(),
            BogusFakers.Ean(),
            0,
            BogusFakers.UnitPrice());

        // Assert
        act.Should().Throw<DomainException>();
    }
}
