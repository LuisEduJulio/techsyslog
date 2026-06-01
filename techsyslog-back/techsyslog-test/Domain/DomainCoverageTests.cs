using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class DomainCoverageTests
{
    [Fact(DisplayName = "Criar pedido sem descrição deve lançar exceção")]
    public void Order_Create_WithoutDescription_ShouldThrow()
    {
        // Act
        var act = () => Techsyslog.Domain.Entities.Order.Create(
            BogusFakers.NewGuid(),
            BogusFakers.OrderNumber(),
            BogusFakers.PersonName(),
            Techsyslog.Domain.ValueObjects.WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits()),
            BogusFakers.EmptyDescription(),
            BogusFakers.CreateAddress(),
            [BogusFakers.CreateOrderItem()],
            BogusFakers.NewGuid());

        // Assert
        act.Should().Throw<DomainException>();
    }
    [Fact(DisplayName = "Finalizar pedido já finalizado deve lançar exceção")]
    public void Order_Finish_WhenAlreadyFinished_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Finished);

        // Act
        var act = () => order.Finish(BogusFakers.UtcNow());

        // Assert
        act.Should().Throw<DomainException>().WithMessage("*already been finished*");
    }
    [Fact(DisplayName = "Cancelar pedido já cancelado deve lançar exceção")]
    public void Order_Cancel_WhenAlreadyCancelled_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Cancelled);

        // Act
        var act = () => order.Cancel();

        // Assert
        act.Should().Throw<DomainException>().WithMessage("*already been cancelled*");
    }
    [Fact(DisplayName = "Criar produto com estoque negativo deve lançar exceção")]
    public void Product_Create_WithNegativeStock_ShouldThrow()
    {
        // Act
        var act = () => Techsyslog.Domain.Entities.Product.Create(
            BogusFakers.NewGuid(),
            BogusFakers.Ean(),
            BogusFakers.ProductName(),
            BogusFakers.ProductValue(),
            -BogusFakers.Quantity());

        // Assert
        act.Should().Throw<DomainException>();
    }
    [Fact(DisplayName = "Decrementar estoque com quantidade inválida deve lançar exceção")]
    public void Product_DecrementStock_WithInvalidQuantity_ShouldThrow()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();

        // Act
        var act = () => product.DecrementStock(0);

        // Assert
        act.Should().Throw<DomainException>();
    }
    [Fact(DisplayName = "Criar notificação deve gerar título não vazio")]
    public void Notification_Create_ShouldTrimTitle()
    {
        // Act
        var notification = BogusFakers.CreateNotification();

        // Assert
        notification.Title.Should().NotBeNullOrWhiteSpace();
    }
}
